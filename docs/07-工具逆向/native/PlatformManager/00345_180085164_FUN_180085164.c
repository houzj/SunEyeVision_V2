
ulonglong FUN_180085164(uint *param_1,uint param_2)

{
  uint uVar1;
  int iVar2;
  ulonglong uVar3;
  uint *puVar4;
  ulonglong uVar5;
  uint uVar6;
  int iVar7;
  ulonglong uVar8;
  
  uVar5 = 0;
  uVar6 = 0;
  uVar3 = uVar5;
  puVar4 = param_1;
  uVar8 = uVar5;
  while ((iVar7 = (int)uVar8, *puVar4 != 0xffffffff && (*puVar4 < param_2))) {
    uVar8 = (ulonglong)(iVar7 + 1);
    uVar3 = uVar3 + 1;
    puVar4 = param_1 + uVar3 * 3;
  }
  puVar4 = param_1 + (longlong)iVar7 * 3;
  if (*puVar4 != param_2) {
    iVar2 = FUN_180085144(param_1);
    func_0x000180745b80(puVar4 + 3,puVar4,(longlong)(iVar2 + iVar7 * -0xc));
    *puVar4 = param_2;
    uVar1 = param_1[(longlong)iVar7 * 3 + 4];
    puVar4[2] = 0;
    puVar4[1] = uVar1;
    uVar1 = *param_1;
    uVar3 = uVar5;
    puVar4 = param_1;
    while (uVar1 != 0xffffffff) {
      puVar4[1] = puVar4[1] + 0xc;
      uVar5 = uVar5 + 1;
      uVar6 = (int)uVar3 + 1;
      uVar3 = (ulonglong)uVar6;
      puVar4 = param_1 + uVar5 * 3;
      uVar1 = *puVar4;
    }
    param_1[(longlong)(int)uVar6 * 3 + 1] = param_1[(longlong)(int)uVar6 * 3 + 1] + 0xc;
  }
  return uVar8;
}

