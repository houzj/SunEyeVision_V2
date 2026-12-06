
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180196520(longlong param_1,undefined8 param_2,longlong param_3,undefined4 param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined1 auStack_98 [32];
  undefined1 local_78 [8];
  undefined8 local_70;
  undefined1 local_68 [56];
  ulonglong local_30;
  
  local_70 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_18019a780(*(longlong *)(param_1 + 8),param_3,"AddEnum","Field does not match message type.")
    ;
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"AddEnum",
                  "Field is singular; the method requires a repeated field.");
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 8) {
    FUN_18019a870(*(undefined8 *)(param_1 + 8),param_3,"AddEnum",8);
  }
  if (*(int *)(*(longlong *)(*(longlong *)(param_1 + 8) + 0x10) + 0x7c) != 3) {
    lVar1 = FUN_180183f40(*(undefined8 *)(param_3 + 0x70),param_4);
    if (lVar1 == 0) {
      local_78[0] = 0;
      uVar2 = FUN_180193b80(local_68,2,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\generated_message_reflection.cc"
                            ,0x597);
      uVar3 = *(undefined8 *)(param_3 + 8);
      uVar2 = FUN_180193d70(uVar2,"AddEnumValue accepts only valid integer values: value ");
      uVar2 = FUN_180193ce0(uVar2,param_4);
      uVar2 = FUN_180193d70(uVar2," unexpected for field ");
      uVar3 = FUN_180193cb0(uVar2,uVar3);
      FUN_180193ca0(local_78,uVar3);
      FUN_180193c40(local_68);
      param_4 = *(undefined4 *)(*(longlong *)(param_3 + 0x88) + 0x10);
    }
  }
  FUN_180196680(param_1,param_2,param_3,param_4);
  return;
}

