
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18019e290(undefined8 param_1,undefined8 param_2,int param_3,longlong param_4)

{
  char cVar1;
  undefined1 *puVar2;
  undefined8 uVar3;
  char *pcVar4;
  undefined1 auStack_a8 [32];
  undefined1 local_88 [8];
  undefined8 local_80;
  undefined1 local_78;
  undefined7 uStack_77;
  undefined8 local_68;
  ulonglong local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_20;
  
  local_80 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  cVar1 = FUN_1801e3290();
  if (cVar1 == '\0') {
    pcVar4 = (char *)0x0;
    if (param_3 == 0) {
      pcVar4 = "parsing";
    }
    else if (param_3 == 1) {
      pcVar4 = "serializing";
    }
    local_60 = 0xf;
    local_68 = 0;
    local_78 = 0;
    FUN_180006300(&local_78,&DAT_18021cf35,0);
    if (param_4 != 0) {
      puVar2 = (undefined1 *)FUN_1801d9ac0(local_58," \'%s\'",param_4);
      if (&local_78 != puVar2) {
        if (0xf < local_60) {
          operator_delete((void *)CONCAT71(uStack_77,local_78));
        }
        local_60 = 0xf;
        local_68 = 0;
        local_78 = 0;
        FUN_18001f540(&local_78,puVar2);
      }
      if (0xf < local_40) {
        operator_delete(local_58[0]);
      }
    }
    local_88[0] = 0;
    uVar3 = FUN_180193b80(local_58,2,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\wire_format_lite.cc"
                          ,0x216);
    uVar3 = FUN_180193d70(uVar3,"String field");
    uVar3 = FUN_180193cb0(uVar3,&local_78);
    uVar3 = FUN_180193d70(uVar3," contains invalid ");
    uVar3 = FUN_180193d70(uVar3,"UTF-8 data when ");
    uVar3 = FUN_180193d70(uVar3,pcVar4);
    uVar3 = FUN_180193d70(uVar3," a protocol ");
    uVar3 = FUN_180193d70(uVar3,"buffer. Use the \'bytes\' type if you intend to send raw ");
    uVar3 = FUN_180193d70(uVar3,"bytes. ");
    FUN_180193ca0(local_88,uVar3);
    FUN_180193c40(local_58);
    if (0xf < local_60) {
      operator_delete((void *)CONCAT71(uStack_77,local_78));
    }
    uVar3 = 0;
  }
  else {
    uVar3 = 1;
  }
  return uVar3;
}

