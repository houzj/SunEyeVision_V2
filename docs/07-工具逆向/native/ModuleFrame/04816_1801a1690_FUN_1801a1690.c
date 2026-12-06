
ulonglong FUN_1801a1690(undefined8 *param_1,longlong *param_2)

{
  byte *pbVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  undefined4 local_res8;
  int local_resc;
  
  pbVar1 = (byte *)*param_1;
  if ((pbVar1 < (byte *)param_1[1]) && (uVar3 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
    *param_1 = pbVar1 + 1;
  }
  else {
    uVar2 = FUN_1801a6bd0();
    uVar3 = uVar2 & 0xffffffff;
    if ((int)uVar2 < 0) goto LAB_1801a1705;
  }
  uVar2 = FUN_1801a5dd0(param_1,&local_res8,uVar3);
  if (-1 < local_resc) {
    uVar2 = (**(code **)(*param_2 + 0x50))(param_2,param_1);
    if ((char)uVar2 != '\0') {
      uVar3 = FUN_1801a5d60(param_1,local_res8);
      return uVar3;
    }
  }
LAB_1801a1705:
  return uVar2 & 0xffffffffffffff00;
}

