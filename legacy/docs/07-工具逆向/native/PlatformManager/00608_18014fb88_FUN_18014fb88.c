
void FUN_18014fb88(longlong param_1)

{
  int *piVar1;
  uint uVar2;
  ulonglong uVar3;
  longlong lVar4;
  longlong lVar5;
  
  while( true ) {
    lVar5 = func_0x00018014f984(param_1 + 0x60,0xffffffff);
    if ((lVar5 == 0) || (*(ulonglong *)(param_1 + 0x48) < *(ulonglong *)(lVar5 + 0x60))) break;
    FUN_18014f7c4(param_1 + 0x60,lVar5);
    if (*(longlong *)(lVar5 + 0x68) == 0) {
      *(uint *)(lVar5 + 0x38) = *(uint *)(lVar5 + 0x38) & 0xffffffef;
      uVar2 = *(uint *)(lVar5 + 0x38);
      if (((uVar2 & 0x40) != 0) &&
         (*(uint *)(lVar5 + 0x38) = uVar2 & 0xffffffbf, (uVar2 & 0x20) != 0)) {
        piVar1 = (int *)(*(longlong *)(lVar5 + 0x10) + 0x10);
        *piVar1 = *piVar1 + -1;
      }
    }
    else {
      uVar3 = func_0x00018014fa20(*(undefined8 *)(lVar5 + 0x60));
      *(ulonglong *)(lVar5 + 0x60) = uVar3;
      if (uVar3 < *(ulonglong *)(param_1 + 0x48)) {
        *(ulonglong *)(lVar5 + 0x60) = *(ulonglong *)(param_1 + 0x48);
      }
      lVar4 = FUN_18014f90c(param_1 + 0x60);
      if (lVar4 != 0) {
        FUN_180149034(0xd);
      }
    }
    (**(code **)(lVar5 + 0x78))(lVar5);
  }
  return;
}

