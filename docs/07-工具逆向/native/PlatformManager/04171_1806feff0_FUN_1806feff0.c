
void FUN_1806feff0(longlong param_1)

{
  int iVar1;
  int iVar2;
  longlong lVar3;
  longlong lVar4;
  undefined8 *puVar5;
  bool bVar6;
  undefined8 uStack_b8;
  longlong lStack_b0;
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined8 uStack_98;
  longlong lStack_90;
  undefined4 uStack_88;
  undefined8 uStack_78;
  longlong lStack_70;
  undefined4 uStack_68;
  undefined4 uStack_64;
  undefined8 uStack_58;
  longlong lStack_50;
  undefined1 auStack_48 [48];
  
  lStack_90 = 0;
  uStack_88 = 0;
  if (*(char *)(param_1 + 0xc) == '\0') {
    uStack_b8 = CONCAT44(uStack_b8._4_4_,2);
    uStack_a8 = lStack_70;
  }
  else {
    lStack_90 = **(longlong **)(param_1 + 0x10);
    uStack_b8 = CONCAT44(uStack_b8._4_4_,1);
  }
  uStack_98 = 0;
  lStack_b0 = 0;
  uStack_78 = uStack_b8;
  lStack_70 = 0;
  uStack_68 = (undefined4)uStack_a8;
  uStack_64 = uStack_a8._4_4_;
  uStack_58 = 0;
  lStack_50 = lStack_90;
  puVar5 = (undefined8 *)FUN_1806fedc0(param_1,auStack_48);
  lVar4 = lStack_50;
  lVar3 = lStack_70;
  iVar2 = (int)uStack_78;
  while( true ) {
    uStack_b8 = *puVar5;
    lStack_b0 = puVar5[1];
    iVar1 = (int)uStack_b8;
    uStack_98 = puVar5[4];
    lStack_90 = puVar5[5];
    uStack_a8 = puVar5[2];
    uStack_a0 = puVar5[3];
    if (iVar1 == iVar2) {
      if (iVar1 == 0) {
        bVar6 = true;
      }
      else if (iVar1 == 1) {
        bVar6 = lStack_90 == lVar4;
      }
      else {
        bVar6 = lStack_b0 == lVar3;
      }
    }
    else {
      bVar6 = false;
    }
    if (bVar6) break;
    puVar5 = (undefined8 *)FUN_1806ff4f0(param_1,&uStack_78,&uStack_b8);
  }
  return;
}

