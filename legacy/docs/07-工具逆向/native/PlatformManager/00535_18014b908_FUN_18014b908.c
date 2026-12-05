
void FUN_18014b908(undefined8 param_1,longlong param_2)

{
  ulonglong uVar1;
  uint uVar2;
  ulonglong uVar3;
  
  uVar1 = 0;
  if (*(longlong *)(param_2 + 0xe8) != 0) {
    func_0x00018074608e();
    *(undefined8 *)(param_2 + 0xe8) = 0;
  }
  if (((*(uint *)(param_2 + 0x38) & 0x2000000) != 0) &&
     (uVar3 = uVar1, 0 < *(int *)(param_2 + 0xf0))) {
    do {
      if (*(longlong *)(*(longlong *)(param_2 + 0xf8) + 0x50 + uVar1) != -1) {
        CloseHandle();
        *(undefined8 *)(*(longlong *)(param_2 + 0xf8) + 0x50 + uVar1) = 0xffffffffffffffff;
      }
      uVar2 = (int)uVar3 + 1;
      uVar1 = uVar1 + 0x60;
      uVar3 = (ulonglong)uVar2;
    } while ((int)uVar2 < *(int *)(param_2 + 0xf0));
  }
  if ((*(uint *)(param_2 + 0x38) & 0x1000) != 0) {
    *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) & 0xfffeffff;
    FUN_18014b8d8(param_2);
  }
  if (((*(uint *)(param_2 + 0x38) & 0x1000) != 0) && (*(longlong *)(param_2 + 0xe0) != -1)) {
    CloseHandle();
    *(undefined8 *)(param_2 + 0xe0) = 0xffffffffffffffff;
  }
  return;
}

