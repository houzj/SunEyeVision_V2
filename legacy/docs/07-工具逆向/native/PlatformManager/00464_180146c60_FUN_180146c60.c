
void FUN_180146c60(longlong *param_1,int param_2)

{
  longlong lVar1;
  undefined4 uVar2;
  
  lVar1 = *(longlong *)(param_1[0xb] + 8);
  if (*param_1 != 0) {
    FUN_18014fae0(*param_1);
  }
  if (*(int *)(lVar1 + 0x2c0) == 0) {
    uVar2 = 0;
    if (param_2 != 0) {
      uVar2 = 0xffffffff;
    }
    *(undefined4 *)(lVar1 + 0x2c0) = uVar2;
  }
  return;
}

