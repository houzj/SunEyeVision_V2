
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801850e0(void)

{
  char *pcVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  char **ppcVar5;
  uint uVar6;
  undefined8 *puVar7;
  undefined1 auStack_108 [32];
  undefined1 local_e8;
  undefined8 *local_d8 [2];
  undefined8 local_c8;
  undefined1 local_c0 [16];
  undefined1 local_b0;
  undefined7 uStack_af;
  undefined8 local_a0;
  ulonglong local_98;
  undefined1 local_90;
  undefined7 uStack_8f;
  undefined8 local_80;
  ulonglong local_78;
  undefined1 local_70;
  undefined7 uStack_6f;
  undefined8 local_60;
  ulonglong local_58;
  char *local_50 [4];
  char *local_30;
  char *local_28;
  char *local_20;
  ulonglong local_18;
  
  local_c8 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  puVar2 = operator_new(0x10);
  puVar4 = (undefined8 *)0x0;
  puVar7 = puVar4;
  local_d8[0] = puVar2;
  if (puVar2 != (undefined8 *)0x0) {
    *puVar2 = 0;
    puVar2[1] = 0;
    uVar3 = FUN_180020380(puVar2);
    *puVar2 = uVar3;
    puVar7 = puVar2;
  }
  local_50[0] = "FileOptions";
  local_50[1] = "MessageOptions";
  local_50[2] = "FieldOptions";
  local_50[3] = "EnumOptions";
  local_30 = "EnumValueOptions";
  local_28 = "ServiceOptions";
  local_20 = "MethodOptions";
  ppcVar5 = local_50;
  DAT_1802b1570 = puVar7;
  do {
    local_98 = 0xf;
    local_a0 = 0;
    local_b0 = 0;
    FUN_180006300(&local_b0,"google.protobuf.",0x10);
    pcVar1 = *ppcVar5;
    uVar3 = FUN_18001f730(&local_90,&local_b0,pcVar1);
    local_e8 = DAT_1802b1584;
    FUN_180091c70(DAT_1802b1570,local_d8,0,uVar3);
    if (0xf < local_78) {
      operator_delete((void *)CONCAT71(uStack_8f,local_90));
    }
    local_78 = 0xf;
    local_80 = 0;
    local_90 = 0;
    if (0xf < local_98) {
      operator_delete((void *)CONCAT71(uStack_af,local_b0));
    }
    local_98 = 0xf;
    local_a0 = 0;
    local_b0 = 0;
    FUN_180006300(&local_b0,"proto",5);
    uVar3 = FUN_18001f730(&local_70,&local_b0,&DAT_18020c974);
    uVar3 = FUN_18001f730(&local_90,uVar3,pcVar1);
    local_e8 = DAT_1802b1584;
    FUN_180091c70(DAT_1802b1570,local_c0,0,uVar3);
    if (0xf < local_78) {
      operator_delete((void *)CONCAT71(uStack_8f,local_90));
    }
    local_78 = 0xf;
    local_80 = 0;
    local_90 = 0;
    if (0xf < local_58) {
      operator_delete((void *)CONCAT71(uStack_6f,local_70));
    }
    local_58 = 0xf;
    local_60 = 0;
    local_70 = 0;
    if (0xf < local_98) {
      operator_delete((void *)CONCAT71(uStack_af,local_b0));
    }
    uVar6 = (int)puVar4 + 1;
    puVar4 = (undefined8 *)(ulonglong)uVar6;
    ppcVar5 = ppcVar5 + 1;
  } while (uVar6 < 7);
  FUN_1801940c0(FUN_180182030);
  return;
}

