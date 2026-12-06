
ulonglong FUN_1807358c0(longlong *param_1,longlong *param_2,longlong *param_3)

{
  ulonglong uVar1;
  int iVar2;
  longlong *plVar3;
  ulonglong uVar4;
  longlong lVar5;
  longlong lVar6;
  uint uVar7;
  undefined1 auStack_18 [16];
  
  plVar3 = (longlong *)(**(code **)(*param_1 + 0xb0))(param_1,auStack_18);
  lVar6 = *plVar3;
  plVar3 = *(longlong **)(lVar6 + 8);
  uVar1 = plVar3[2];
  if (0xf < (ulonglong)plVar3[3]) {
    plVar3 = (longlong *)*plVar3;
  }
  uVar4 = 0x13;
  if (uVar1 < 0x13) {
    uVar4 = uVar1;
  }
  if (uVar4 == 0) {
    iVar2 = 0;
  }
  else {
    iVar2 = func_0x00018074660a(plVar3,&UNK_180772c00);
  }
  uVar4 = (ulonglong)iVar2;
  if (uVar4 == 0) {
    if (uVar1 < 0x13) goto code_r0x000180735978;
    uVar4 = CONCAT71((int7)(int3)((uint)iVar2 >> 8),uVar1 != 0x13);
  }
  if ((int)uVar4 == 0) {
    uVar7 = 1;
    lVar5 = FUN_1806d5b00(lVar6,1);
    *param_2 = lVar5;
    lVar6 = FUN_1806d5b00(lVar6,2);
    *param_3 = lVar6;
    if ((((*param_2 == 0) || (*(int *)(*param_2 + 0x3c) != 9)) || (lVar6 == 0)) ||
       (*(int *)(lVar6 + 0x3c) != 0xc)) {
      uVar7 = 0;
    }
    return (ulonglong)uVar7;
  }
code_r0x000180735978:
  return uVar4 & 0xffffffffffffff00;
}

