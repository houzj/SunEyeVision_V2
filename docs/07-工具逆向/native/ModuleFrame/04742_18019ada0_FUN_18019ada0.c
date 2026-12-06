
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18019ada0(longlong param_1,longlong param_2,longlong param_3,undefined4 param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined1 auStack_b8 [32];
  longlong local_98;
  undefined1 local_88 [8];
  undefined4 local_80 [2];
  undefined8 local_78;
  undefined1 local_70 [56];
  ulonglong local_38;
  
  local_78 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  local_80[0] = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_18019a780(*(longlong *)(param_1 + 8),param_3,"SetEnumValue",
                  "Field does not match message type.");
  }
  if (*(int *)(param_3 + 0x40) == 3) {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"SetEnumValue",
                  "Field is repeated; the method requires a singular field.");
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 8) {
    FUN_18019a870(*(undefined8 *)(param_1 + 8),param_3,"SetEnumValue",8);
  }
  if (*(int *)(*(longlong *)(*(longlong *)(param_1 + 8) + 0x10) + 0x7c) != 3) {
    lVar1 = FUN_180183f40(*(undefined8 *)(param_3 + 0x70),param_4);
    if (lVar1 == 0) {
      local_88[0] = 0;
      uVar2 = FUN_180193b80(local_70,2,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\generated_message_reflection.cc"
                            ,0x531);
      uVar3 = *(undefined8 *)(param_3 + 8);
      uVar2 = FUN_180193d70(uVar2,"SetEnumValue accepts only valid integer values: value ");
      uVar2 = FUN_180193ce0(uVar2,param_4);
      uVar2 = FUN_180193d70(uVar2," unexpected for field ");
      uVar3 = FUN_180193cb0(uVar2,uVar3);
      FUN_180193ca0(local_88,uVar3);
      FUN_180193c40(local_70);
      param_4 = *(undefined4 *)(*(longlong *)(param_3 + 0x88) + 0x10);
    }
  }
  local_80[0] = param_4;
  if (*(char *)(param_3 + 0x44) == '\0') {
    FUN_180194f50(param_1,param_2,param_3,local_80);
  }
  else {
    local_98 = param_3;
    FUN_1801e1fc0(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),
                  *(undefined1 *)(param_3 + 0x3c),param_4);
  }
  return;
}

