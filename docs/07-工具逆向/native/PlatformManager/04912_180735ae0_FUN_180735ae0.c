
int FUN_180735ae0(longlong param_1,int *param_2,longlong *param_3,uint *param_4)

{
  uint uVar1;
  int iVar2;
  int iVar3;
  ulonglong uVar4;
  uint auStackX_8 [2];
  uint auStackX_10 [2];
  
  iVar3 = 0;
  *param_2 = 0;
  *param_3 = 0;
  *param_4 = 0;
  iVar2 = func_0x00018073b8f0(param_1,*(undefined8 *)(param_1 + 0x60),
                              *(longlong *)(param_1 + 0x78) + *(longlong *)(param_1 + 0x108),0);
  if (iVar2 != 0) {
    return -1;
  }
  iVar2 = FUN_180736640(param_1,*(undefined8 *)(param_1 + 0x60),auStackX_8);
  if (iVar2 == 0) {
    if (auStackX_8[0] != 0x4034b50) {
      iVar3 = -0x67;
    }
  }
  else {
    iVar3 = -1;
  }
  iVar2 = FUN_180736890(param_1,*(undefined8 *)(param_1 + 0x60),auStackX_8);
  if (iVar2 != 0) {
    iVar3 = -1;
  }
  iVar2 = FUN_180736890(param_1,*(undefined8 *)(param_1 + 0x60),auStackX_10);
  if (iVar2 != 0) {
    iVar3 = -1;
  }
  iVar2 = FUN_180736890(param_1,*(undefined8 *)(param_1 + 0x60),auStackX_8);
  if (iVar2 == 0) {
    if ((iVar3 == 0) &&
       (((uVar1 = *(uint *)(param_1 + 0xbc), auStackX_8[0] != uVar1 || ((uVar1 & 0xfffffff3) != 0))
        || (uVar1 == 4)))) {
      iVar3 = -0x67;
    }
  }
  else {
    iVar3 = -1;
  }
  iVar2 = FUN_180736640(param_1,*(undefined8 *)(param_1 + 0x60),auStackX_8);
  if (iVar2 != 0) {
    iVar3 = -1;
  }
  iVar2 = FUN_180736640(param_1,*(undefined8 *)(param_1 + 0x60),auStackX_8);
  if (iVar2 == 0) {
    if (((iVar3 == 0) && (auStackX_8[0] != *(uint *)(param_1 + 0xc4))) &&
       ((auStackX_10[0] & 8) == 0)) {
      iVar3 = -0x67;
    }
  }
  else {
    iVar3 = -1;
  }
  iVar2 = FUN_180736640(param_1,*(undefined8 *)(param_1 + 0x60),auStackX_8);
  if (iVar2 == 0) {
    if (((auStackX_8[0] != 0xffffffff) && (iVar3 == 0)) &&
       (((ulonglong)auStackX_8[0] != *(ulonglong *)(param_1 + 200) && ((auStackX_10[0] & 8) == 0))))
    {
      iVar3 = -0x67;
    }
  }
  else {
    iVar3 = -1;
  }
  iVar2 = FUN_180736640(param_1,*(undefined8 *)(param_1 + 0x60),auStackX_8);
  if (iVar2 == 0) {
    if ((((auStackX_8[0] != 0xffffffff) && (iVar3 == 0)) &&
        ((ulonglong)auStackX_8[0] != *(ulonglong *)(param_1 + 0xd0))) && ((auStackX_10[0] & 8) == 0)
       ) {
      iVar3 = -0x67;
    }
  }
  else {
    iVar3 = -1;
  }
  iVar2 = FUN_180736890(param_1,*(undefined8 *)(param_1 + 0x60),auStackX_8);
  uVar4 = (ulonglong)auStackX_8[0];
  if (iVar2 == 0) {
    if ((iVar3 == 0) && (auStackX_8[0] != *(uint *)(param_1 + 0xd8))) {
      iVar3 = -0x67;
    }
  }
  else {
    iVar3 = -1;
  }
  *param_2 = *param_2 + auStackX_8[0];
  iVar2 = FUN_180736890(param_1,*(undefined8 *)(param_1 + 0x60),auStackX_8);
  if (iVar2 != 0) {
    iVar3 = -1;
  }
  *param_3 = uVar4 + 0x1e + *(longlong *)(param_1 + 0x108);
  *param_4 = auStackX_8[0];
  *param_2 = *param_2 + auStackX_8[0];
  return iVar3;
}

