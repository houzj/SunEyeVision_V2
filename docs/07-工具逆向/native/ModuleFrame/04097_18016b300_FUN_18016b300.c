
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18016b300(undefined8 param_1,longlong param_2)

{
  char cVar1;
  undefined8 uVar2;
  undefined1 auStack_78 [32];
  undefined1 local_58 [4];
  undefined4 local_54;
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  local_54 = 0;
  if (*(int *)(param_2 + 0x40) != 3) {
    local_58[0] = 0;
    uVar2 = FUN_180193b80(local_48,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\message.cc",0x1ac);
    local_54 = 1;
    uVar2 = FUN_180193d70(uVar2,"CHECK failed: field->is_repeated(): ");
    FUN_180193ca0(local_58,uVar2);
    FUN_180193c40(local_48);
  }
  switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(param_2 + 0x3c) * 4)) {
  case 1:
  case 8:
    uVar2 = FUN_18016dd40();
    break;
  case 2:
    uVar2 = FUN_18016dec0();
    break;
  case 3:
    uVar2 = FUN_18016dda0();
    break;
  case 4:
    uVar2 = FUN_18016df20();
    break;
  case 5:
    uVar2 = FUN_18016de60();
    break;
  case 6:
    uVar2 = FUN_18016de00();
    break;
  case 7:
    uVar2 = FUN_18016df80();
    break;
  case 9:
    uVar2 = FUN_18016e0a0();
    break;
  case 10:
    cVar1 = FUN_180191e60(param_2);
    if (cVar1 == '\0') {
      uVar2 = FUN_18016e040();
    }
    else {
      uVar2 = FUN_18016dfe0();
    }
    break;
  default:
    local_58[0] = 0;
    uVar2 = FUN_180193b80(local_48,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\message.cc",0x1c8);
    uVar2 = FUN_180193d70(uVar2,"Should not reach here.");
    FUN_180193ca0(local_58,uVar2);
    FUN_180193c40(local_48);
    uVar2 = 0;
  }
  return uVar2;
}

