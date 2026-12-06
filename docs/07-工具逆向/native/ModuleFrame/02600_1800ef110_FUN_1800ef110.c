
undefined8
FUN_1800ef110(undefined8 param_1,longlong *param_2,int param_3,undefined4 *param_4,int *param_5)

{
  undefined4 *puVar1;
  undefined8 uVar2;
  longlong lVar3;
  int iVar4;
  
  lVar3 = (param_2[1] - *param_2) / 6 + (param_2[1] - *param_2 >> 0x3f);
  iVar4 = (int)(lVar3 >> 2) - (int)(lVar3 >> 0x3f);
  *param_5 = iVar4;
  if ((ulonglong)((param_2[1] - *param_2) / 0x18) <= (ulonglong)(longlong)param_3) {
    uVar2 = 0xe0000014;
    if (iVar4 == 0) {
      uVar2 = 0xe0000314;
    }
    return uVar2;
  }
  puVar1 = (undefined4 *)(*param_2 + (longlong)param_3 * 0x18);
  *param_4 = *puVar1;
  param_4[1] = puVar1[1];
  FUN_18007dd70(param_4 + 2);
  return 0;
}

