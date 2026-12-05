
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801b2320(longlong param_1,longlong param_2,undefined8 param_3)

{
  undefined4 uVar1;
  char *pcVar2;
  char cVar3;
  char *pcVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  undefined1 auStack_a8 [32];
  undefined1 local_88 [4];
  undefined4 local_84;
  undefined8 local_80;
  undefined1 local_78;
  undefined7 uStack_77;
  undefined8 local_68;
  ulonglong local_60;
  void *local_40 [3];
  ulonglong local_28;
  ulonglong local_20;
  
  local_80 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  pcVar2 = *(char **)(param_2 + 0x30);
  if (*(longlong *)(pcVar2 + 0x10) != 0) {
    pcVar4 = pcVar2;
    if (0xf < *(ulonglong *)(pcVar2 + 0x18)) {
      pcVar4 = *(char **)pcVar2;
    }
    if (*pcVar4 == '.') {
      local_84 = *(undefined4 *)(param_2 + 0x20);
      uVar5 = FUN_18008d0b0(pcVar2,local_40,1);
      uVar5 = FUN_1801b1f30(&local_78,uVar5,&local_84);
      cVar3 = FUN_1801b0860(param_1 + 0x20,uVar5,param_3);
      if (0xf < local_60) {
        operator_delete((void *)CONCAT71(uStack_77,local_78));
      }
      local_60 = 0xf;
      local_68 = 0;
      local_78 = 0;
      if (0xf < local_28) {
        operator_delete(local_40[0]);
      }
      if (cVar3 == '\0') {
        local_88[0] = 0;
        uVar6 = FUN_180193b80(&local_78,2,
                              "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor_database.cc"
                              ,0xa0);
        uVar1 = *(undefined4 *)(param_2 + 0x20);
        uVar5 = *(undefined8 *)(param_2 + 0x18);
        uVar7 = *(undefined8 *)(param_2 + 0x30);
        uVar6 = FUN_180193d70(uVar6,
                              "Extension conflicts with extension already in database: extend ");
        uVar7 = FUN_180193cb0(uVar6,uVar7);
        uVar7 = FUN_180193d70(uVar7,&DAT_180212ea0);
        uVar5 = FUN_180193cb0(uVar7,uVar5);
        uVar5 = FUN_180193d70(uVar5,&DAT_180230508);
        uVar5 = FUN_180193ce0(uVar5,uVar1);
        uVar5 = FUN_180193d70(uVar5,&DAT_180212ea4);
        FUN_180193ca0(local_88,uVar5);
        FUN_180193c40(&local_78);
        return 0;
      }
    }
  }
  return 1;
}

