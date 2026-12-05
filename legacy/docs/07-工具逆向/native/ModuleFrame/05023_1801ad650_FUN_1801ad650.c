
void FUN_1801ad650(longlong param_1)

{
  int iVar1;
  int iVar2;
  longlong lVar3;
  longlong lVar4;
  undefined8 *puVar5;
  bool bVar6;
  undefined8 local_b8;
  longlong lStack_b0;
  undefined8 local_a8;
  undefined8 uStack_a0;
  undefined8 local_98;
  longlong lStack_90;
  undefined4 local_88;
  undefined8 local_78;
  longlong lStack_70;
  undefined4 local_68;
  undefined4 uStack_64;
  undefined8 local_58;
  longlong lStack_50;
  undefined1 local_48 [48];
  
  lStack_90 = 0;
  local_88 = 0;
  if (*(char *)(param_1 + 0xc) == '\0') {
    local_b8 = CONCAT44(local_b8._4_4_,2);
    local_a8 = lStack_70;
  }
  else {
    lStack_90 = **(longlong **)(param_1 + 0x10);
    local_b8 = CONCAT44(local_b8._4_4_,1);
  }
  local_98 = 0;
  lStack_b0 = 0;
  local_78 = local_b8;
  lStack_70 = 0;
  local_68 = (undefined4)local_a8;
  uStack_64 = local_a8._4_4_;
  local_58 = 0;
  lStack_50 = lStack_90;
  puVar5 = (undefined8 *)FUN_1801ad420(param_1,local_48);
  lVar4 = lStack_50;
  lVar3 = lStack_70;
  iVar2 = (int)local_78;
  while( true ) {
    local_b8 = *puVar5;
    lStack_b0 = puVar5[1];
    iVar1 = (int)local_b8;
    local_98 = puVar5[4];
    lStack_90 = puVar5[5];
    local_a8 = puVar5[2];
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
    puVar5 = (undefined8 *)FUN_1801adb50(param_1,&local_78,&local_b8);
  }
  return;
}

