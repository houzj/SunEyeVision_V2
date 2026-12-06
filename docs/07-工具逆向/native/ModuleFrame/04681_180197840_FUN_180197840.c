
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_180197840(longlong param_1,longlong param_2,longlong param_3)

{
  char cVar1;
  ulonglong uVar2;
  uint *puVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined1 auStack_88 [32];
  undefined1 local_68 [4];
  undefined4 local_64;
  undefined8 local_60;
  undefined1 local_58 [56];
  ulonglong local_20;
  
  local_60 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  local_64 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_18019a780(*(longlong *)(param_1 + 8),param_3,"FieldSize",
                  "Field does not match message type.");
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"FieldSize",
                  "Field is singular; the method requires a repeated field.");
  }
  if (*(char *)(param_3 + 0x44) == '\0') {
    switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4)) {
    case 1:
    case 8:
      puVar3 = (uint *)FUN_180194b60(param_1,param_2,param_3);
      uVar2 = (ulonglong)*puVar3;
      break;
    case 2:
      puVar3 = (uint *)FUN_180194b60(param_1,param_2,param_3);
      uVar2 = (ulonglong)*puVar3;
      break;
    case 3:
      puVar3 = (uint *)FUN_180194b60(param_1,param_2,param_3);
      uVar2 = (ulonglong)*puVar3;
      break;
    case 4:
      puVar3 = (uint *)FUN_180194b60(param_1,param_2,param_3);
      uVar2 = (ulonglong)*puVar3;
      break;
    case 5:
      puVar3 = (uint *)FUN_180194b60(param_1,param_2,param_3);
      uVar2 = (ulonglong)*puVar3;
      break;
    case 6:
      puVar3 = (uint *)FUN_180194b60(param_1,param_2,param_3);
      uVar2 = (ulonglong)*puVar3;
      break;
    case 7:
      puVar3 = (uint *)FUN_180194b60(param_1,param_2,param_3);
      uVar2 = (ulonglong)*puVar3;
      break;
    case 9:
    case 10:
      cVar1 = FUN_180191e60(param_3);
      if (cVar1 == '\0') {
        lVar4 = FUN_180194b60(param_1,param_2,param_3);
        uVar2 = (ulonglong)*(uint *)(lVar4 + 8);
      }
      else {
        uVar5 = FUN_180194b60(param_1,param_2,param_3);
        lVar4 = FUN_1801aa320(uVar5);
        uVar2 = (ulonglong)*(uint *)(lVar4 + 8);
      }
      break;
    default:
      local_68[0] = 0;
      uVar5 = FUN_180193b80(local_58,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\generated_message_reflection.cc"
                            ,0x31c);
      uVar5 = FUN_180193d70(uVar5,"Can\'t get here.");
      FUN_180193ca0(local_68,uVar5);
      FUN_180193c40(local_58);
      uVar2 = 0;
    }
  }
  else {
    uVar2 = FUN_1801ddee0(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38));
  }
  return uVar2;
}

