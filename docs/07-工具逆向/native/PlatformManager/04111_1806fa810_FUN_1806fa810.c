
undefined8 FUN_1806fa810(longlong *param_1,undefined8 param_2)

{
  longlong lVar1;
  ulonglong uVar2;
  undefined7 uVar3;
  int *piVar4;
  bool bVar5;
  int aiStack_e8 [2];
  undefined8 uStack_e0;
  undefined8 uStack_d8;
  undefined8 uStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined4 uStack_b8;
  int aiStack_b0 [2];
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined8 uStack_98;
  undefined8 uStack_90;
  undefined8 uStack_88;
  int aiStack_80 [2];
  longlong lStack_78;
  ulonglong uStack_58;
  
  uStack_b8 = 0;
  lVar1 = (**(code **)(*param_1 + 0x78))();
  FUN_1806ffdd0(lVar1,aiStack_80,param_2);
  if (*(char *)(lVar1 + 0xc) == '\0') {
    aiStack_e8[0] = 0;
    aiStack_e8[1] = 0;
    uStack_d0 = 0;
    aiStack_b0[0] = 2;
    uStack_88 = 0;
    piVar4 = aiStack_b0;
    uStack_a8 = 0;
    uStack_a0 = uStack_e0;
    uStack_98 = uStack_d8;
    uStack_90 = 0;
  }
  else {
    aiStack_e8[0] = 1;
    uStack_e0 = 0;
    uStack_c8 = 0;
    uStack_c0 = **(undefined8 **)(lVar1 + 0x10);
    piVar4 = aiStack_e8;
  }
  uVar2 = *(ulonglong *)(piVar4 + 10);
  if (aiStack_80[0] == *piVar4) {
    uVar3 = (undefined7)(uVar2 >> 8);
    if (aiStack_80[0] == 0) {
      uVar2 = CONCAT71(uVar3,1);
      bVar5 = true;
    }
    else {
      if (aiStack_80[0] == 1) {
        bVar5 = uStack_58 == uVar2;
      }
      else {
        bVar5 = lStack_78 == *(longlong *)(piVar4 + 2);
      }
      uVar2 = CONCAT71(uVar3,bVar5);
    }
  }
  else {
    uVar2 = uVar2 & 0xffffffffffffff00;
    bVar5 = false;
  }
  return CONCAT71((int7)(uVar2 >> 8),!bVar5);
}

