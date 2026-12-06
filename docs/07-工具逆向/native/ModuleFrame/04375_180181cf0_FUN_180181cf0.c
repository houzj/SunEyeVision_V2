
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 * FUN_180181cf0(longlong param_1,undefined1 *param_2,char param_3)

{
  undefined8 uVar1;
  char *pcVar2;
  undefined1 auStack_e8 [32];
  undefined1 local_c8 [4];
  undefined4 local_c4;
  undefined8 local_c0;
  undefined1 local_b8;
  undefined7 uStack_b7;
  undefined8 local_a8;
  ulonglong local_a0;
  void *local_98 [3];
  ulonglong local_80;
  undefined1 local_60 [56];
  ulonglong local_28;
  
  local_c0 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  local_c4 = 0;
  if (*(char *)(param_1 + 0x80) == '\0') {
    local_c8[0] = 0;
    uVar1 = FUN_180193b80(local_98,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc",
                          0x692);
    local_c4 = 1;
    uVar1 = FUN_180193d70(uVar1,"CHECK failed: has_default_value(): ");
    uVar1 = FUN_180193d70(uVar1,"No default value");
    FUN_180193ca0(local_c8,uVar1);
    FUN_180193c40(local_98);
  }
  switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(param_1 + 0x3c) * 4)) {
  case 1:
    FUN_1801afc70(param_2,*(undefined4 *)(param_1 + 0x88));
    break;
  case 2:
    FUN_1801afd60(param_2,*(undefined8 *)(param_1 + 0x88));
    break;
  case 3:
    FUN_1801afcf0(param_2,*(undefined4 *)(param_1 + 0x88));
    break;
  case 4:
    FUN_1801afdf0(param_2,*(undefined8 *)(param_1 + 0x88));
    break;
  case 5:
    FUN_1801afb70(param_2,*(undefined8 *)(param_1 + 0x88));
    break;
  case 6:
    FUN_1801afbf0(param_2,*(undefined4 *)(param_1 + 0x88));
    break;
  case 7:
    pcVar2 = "false";
    if (*(char *)(param_1 + 0x88) != '\0') {
      pcVar2 = "true";
    }
    FUN_180006280(param_2,pcVar2);
    break;
  case 8:
    uVar1 = **(undefined8 **)(param_1 + 0x88);
    goto LAB_180181f13;
  case 9:
    if (param_3 != '\0') {
      uVar1 = FUN_1801af090(local_98,*(undefined8 *)(param_1 + 0x88));
      uVar1 = FUN_180150750(&local_b8,&DAT_18020ca24,uVar1);
      FUN_18001f730(param_2,uVar1,&DAT_18020ca24);
      if (0xf < local_a0) {
        operator_delete((void *)CONCAT71(uStack_b7,local_b8));
      }
      local_a0 = 0xf;
      local_a8 = 0;
      local_b8 = 0;
      if (local_80 < 0x10) {
        return param_2;
      }
      operator_delete(local_98[0]);
      return param_2;
    }
    uVar1 = *(undefined8 *)(param_1 + 0x88);
    if (*(int *)(param_1 + 0x3c) == 0xc) {
      FUN_1801af090(param_2,uVar1);
      return param_2;
    }
LAB_180181f13:
    FUN_180006220(param_2,uVar1);
    break;
  case 10:
    local_c8[0] = 0;
    uVar1 = FUN_180193b80(local_60,2,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc",
                          0x6b8);
    uVar1 = FUN_180193d70(uVar1,"Messages can\'t have default values!");
    FUN_180193ca0(local_c8,uVar1);
    FUN_180193c40(local_60);
  default:
    local_c8[0] = 0;
    uVar1 = FUN_180193b80(local_60,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc",
                          0x6bb);
    uVar1 = FUN_180193d70(uVar1,"Can\'t get here: failed to get default value as string");
    FUN_180193ca0(local_c8,uVar1);
    FUN_180193c40(local_60);
    *(undefined8 *)(param_2 + 0x18) = 0xf;
    *(undefined8 *)(param_2 + 0x10) = 0;
    *param_2 = 0;
    FUN_180006300(param_2,&DAT_18021cf35,0);
  }
  return param_2;
}

