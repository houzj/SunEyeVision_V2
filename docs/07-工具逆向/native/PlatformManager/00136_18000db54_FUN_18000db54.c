
void FUN_18000db54(int *param_1)

{
  int iVar1;
  longlong lVar2;
  
  if (*(longlong *)(param_1 + 4) != 0) {
    iVar1 = 0;
    if (0 < *param_1) {
      lVar2 = 0;
      do {
        iVar1 = iVar1 + 1;
        *(undefined4 *)(lVar2 + *(longlong *)(param_1 + 4)) = 0;
        lVar2 = lVar2 + 4;
      } while (iVar1 < *param_1);
    }
    func_0x00018074608e(*(undefined8 *)(param_1 + 4));
    param_1[4] = 0;
    param_1[5] = 0;
    *param_1 = 0;
    param_1[1] = 0;
    param_1[2] = 0;
  }
  return;
}

