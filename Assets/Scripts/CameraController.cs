using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public float sensitivity = 0.3f; // 마우스 감도 조절 변수
    private Vector2 lookInput; // 마우스 입력 값을 저장할 변수
    private Vector3 moveInput; // WASD 입력 값을 저장할 변수
    private float xRotation = 0f; // 카메라 회전 각도 (Y축)
    //private float yRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;   // 마우스 커서를 화면 안에서 고정
        Cursor.visible = false;                     // 마우스 커서를 보이지 않도록 설정
    }

    // Input Actions에서 Look Action에 연결된 값을 받아옵니다.
    public void OnLook(InputValue value)
    {
        lookInput = value.Get<Vector2>() * sensitivity;
    }

    // Input Actions에서 Move Action에 연결된 값을 받아옵니다.
    public void OnMove(InputValue value)
    {
        Vector2 move = value.Get<Vector2>();
        moveInput = new Vector3(move.x, 0, move.y);
    }

    void Update()
    {
        // 마우스 움직임에 따른 카메라 회전
        xRotation -= lookInput.y; // 마우스 Y축 움직임을 상하 회전으로 사용
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // 상하 회전 각도 제한
        //yRotation += lookInput.x;
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f); // 카메라의 로컬 회전을 적용

        //transform.Rotate(Vector3.up * lookInput.x); // 마우스 X축 움직임을 좌우 회전으로 사용

        // 키보드 입력에 따른 카메라 이동
        //transform.Translate(moveInput * Time.deltaTime);
    }
}