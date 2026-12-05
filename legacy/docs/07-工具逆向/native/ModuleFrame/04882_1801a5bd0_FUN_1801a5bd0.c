
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801a5bd0(int *param_1)

{
  undefined8 uVar1;
  undefined1 auStack_78 [32];
  undefined1 local_58 [8];
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  if ((*(longlong **)(param_1 + 4) != (longlong *)0x0) &&
     (0 < (param_1[2] - *param_1) + param_1[7] + param_1[0xb])) {
    (**(code **)(**(longlong **)(param_1 + 4) + 0x10))();
    param_1[6] = param_1[6] + ((*param_1 - param_1[2]) - param_1[0xb]);
    *(undefined8 *)(param_1 + 2) = *(undefined8 *)param_1;
    param_1[0xb] = 0;
    param_1[7] = 0;
  }
  if (param_1[0xd] == -2) {
    local_58[0] = 0;
    uVar1 = FUN_180193b80(local_48,1,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\coded_stream.cc"
                          ,0x51);
    uVar1 = FUN_180193d70(uVar1,"The total number of bytes read was ");
    uVar1 = FUN_180193ce0(uVar1,param_1[6]);
    FUN_180193ca0(local_58,uVar1);
    FUN_180193c40(local_48);
  }
  return;
}

