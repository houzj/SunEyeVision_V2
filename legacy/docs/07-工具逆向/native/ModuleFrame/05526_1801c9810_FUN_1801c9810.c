
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801c9810(longlong param_1)

{
  char cVar1;
  undefined8 uVar2;
  undefined1 auStack_78 [32];
  undefined1 local_58 [8];
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  if (*(int *)(param_1 + 0x40) == 3) {
    switch(*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_1 + 0x3c) * 4) + -1) {
    case 0:
    case 1:
    case 2:
    case 3:
    case 4:
    case 5:
    case 6:
    case 7:
      uVar2 = 0x10;
      break;
    case 8:
      uVar2 = 0x18;
      break;
    case 9:
      cVar1 = FUN_180191e60(param_1);
      uVar2 = 0x18;
      if (cVar1 != '\0') {
        uVar2 = 0x58;
      }
      break;
    default:
switchD_1801c985a_default:
      local_58[0] = 0;
      uVar2 = FUN_180193b80(local_48,2,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\dynamic_message.cc"
                            ,0xa1);
      uVar2 = FUN_180193d70(uVar2,"Can\'t get here.");
      FUN_180193ca0(local_58,uVar2);
      FUN_180193c40(local_48);
      uVar2 = 0;
    }
  }
  else {
    switch(*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_1 + 0x3c) * 4) + -1) {
    case 0:
    case 2:
    case 5:
    case 7:
      uVar2 = 4;
      break;
    case 1:
    case 3:
    case 4:
    case 8:
    case 9:
      uVar2 = 8;
      break;
    case 6:
      uVar2 = 1;
      break;
    default:
      goto switchD_1801c985a_default;
    }
  }
  return uVar2;
}

