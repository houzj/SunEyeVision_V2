
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801d4640(longlong *param_1,int param_2,int param_3,undefined8 param_4)

{
  undefined8 uVar1;
  undefined8 uVar2;
  undefined1 auStack_98 [32];
  undefined1 local_78 [8];
  undefined8 local_70;
  undefined1 local_68 [56];
  ulonglong local_30;
  
  local_70 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  *(undefined1 *)((longlong)param_1 + 0xf9) = 1;
  if ((longlong *)*param_1 == (longlong *)0x0) {
    local_78[0] = 0;
    if (param_2 < 0) {
      uVar1 = FUN_180193b80(local_68,2,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\text_format.cc",
                            0x12f);
      uVar2 = *(undefined8 *)(param_1[0x1d] + 8);
      uVar1 = FUN_180193d70(uVar1,"Error parsing text-format ");
      uVar2 = FUN_180193cb0(uVar1,uVar2);
      uVar2 = FUN_180193d70(uVar2,&DAT_18022ff24);
      uVar2 = FUN_180193cb0(uVar2,param_4);
      FUN_180193ca0(local_78,uVar2);
      FUN_180193c40(local_68);
    }
    else {
      uVar1 = FUN_180193b80(local_68,2,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\text_format.cc",
                            0x12a);
      uVar2 = *(undefined8 *)(param_1[0x1d] + 8);
      uVar1 = FUN_180193d70(uVar1,"Error parsing text-format ");
      uVar2 = FUN_180193cb0(uVar1,uVar2);
      uVar2 = FUN_180193d70(uVar2,&DAT_18022ff24);
      uVar2 = FUN_180193ce0(uVar2,param_2 + 1);
      uVar2 = FUN_180193d70(uVar2,&DAT_180230714);
      uVar2 = FUN_180193ce0(uVar2,param_3 + 1);
      uVar2 = FUN_180193d70(uVar2,&DAT_18022ff24);
      uVar2 = FUN_180193cb0(uVar2,param_4);
      FUN_180193ca0(local_78,uVar2);
      FUN_180193c40(local_68);
    }
  }
  else {
    (**(code **)(*(longlong *)*param_1 + 8))();
  }
  return;
}

