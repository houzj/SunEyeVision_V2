
void FUN_1806ecb70(longlong param_1,longlong param_2,longlong param_3,int param_4,longlong param_5)

{
  undefined4 uVar1;
  longlong lVar2;
  
  if (*(longlong *)(param_5 + 0x18) != *(longlong *)(param_3 + 0x70)) {
    FUN_1806ebe30(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768de0,param_5,0);
  }
  uVar1 = *(undefined4 *)(param_5 + 0x10);
  if (*(char *)(param_3 + 0x44) != '\0') {
    FUN_180734530(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),param_4,uVar1);
    return;
  }
  lVar2 = func_0x0001806e6830(param_1,param_2,param_3);
  *(undefined4 *)(*(longlong *)(lVar2 + 8) + 8 + (longlong)param_4 * 4) = uVar1;
  return;
}

