
undefined8 FUN_1801a8e70(longlong *param_1,undefined8 param_2)

{
  longlong lVar1;
  ulonglong uVar2;
  undefined7 uVar3;
  int *piVar4;
  bool bVar5;
  int local_e8 [2];
  undefined8 uStack_e0;
  undefined8 uStack_d8;
  undefined8 uStack_d0;
  undefined8 uStack_c8;
  undefined8 local_c0;
  undefined4 local_b8;
  int local_b0 [2];
  undefined8 local_a8;
  undefined8 uStack_a0;
  undefined8 local_98;
  undefined8 uStack_90;
  undefined8 local_88;
  int local_80 [2];
  longlong local_78;
  ulonglong local_58;
  
  local_b8 = 0;
  lVar1 = (**(code **)(*param_1 + 0x78))();
  FUN_1801ae430(lVar1,local_80,param_2);
  if (*(char *)(lVar1 + 0xc) == '\0') {
    local_e8[0] = 0;
    local_e8[1] = 0;
    uStack_d0 = 0;
    local_b0[0] = 2;
    local_88 = 0;
    piVar4 = local_b0;
    local_a8 = 0;
    uStack_a0 = uStack_e0;
    local_98 = uStack_d8;
    uStack_90 = 0;
  }
  else {
    local_e8[0] = 1;
    uStack_e0 = 0;
    uStack_c8 = 0;
    local_c0 = **(undefined8 **)(lVar1 + 0x10);
    piVar4 = local_e8;
  }
  uVar2 = *(ulonglong *)(piVar4 + 10);
  if (local_80[0] == *piVar4) {
    uVar3 = (undefined7)(uVar2 >> 8);
    if (local_80[0] == 0) {
      uVar2 = CONCAT71(uVar3,1);
      bVar5 = true;
    }
    else {
      if (local_80[0] == 1) {
        bVar5 = local_58 == uVar2;
      }
      else {
        bVar5 = local_78 == *(longlong *)(piVar4 + 2);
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

