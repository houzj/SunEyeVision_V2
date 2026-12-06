
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801a6d00(longlong *param_1)

{
  int iVar1;
  longlong *plVar2;
  char cVar3;
  undefined8 uVar4;
  undefined1 auStack_88 [32];
  undefined1 local_68 [4];
  int local_64 [3];
  longlong local_58 [2];
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_58[1] = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  local_64[1] = 0;
  if (((*(int *)((longlong)param_1 + 0x2c) < 1) && (*(int *)((longlong)param_1 + 0x1c) < 1)) &&
     ((int)param_1[3] != (int)param_1[5])) {
    if ((-1 < *(int *)((longlong)param_1 + 0x34)) &&
       (*(int *)((longlong)param_1 + 0x34) <= (int)param_1[3])) {
      local_68[0] = 0;
      uVar4 = FUN_180193b80(local_48,1,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\coded_stream.cc"
                            ,0x25c);
      uVar4 = FUN_180193d70(uVar4,
                            "Reading dangerously large protocol message.  If the message turns out to be larger than "
                           );
      uVar4 = FUN_180193ce0(uVar4,(int)param_1[6]);
      uVar4 = FUN_180193d70(uVar4,
                            " bytes, parsing will be halted for security reasons.  To increase the limit (or to disable these warnings), see CodedInputStream::SetTotalBytesLimit() in google/protobuf/io/coded_stream.h."
                           );
      FUN_180193ca0(local_68,uVar4);
      FUN_180193c40(local_48);
      *(undefined4 *)((longlong)param_1 + 0x34) = 0xfffffffe;
    }
    plVar2 = (longlong *)param_1[2];
    do {
      cVar3 = (**(code **)(*plVar2 + 8))(plVar2,local_58,local_64);
      if (cVar3 == '\0') {
        *param_1 = 0;
        param_1[1] = 0;
        goto LAB_1801a6ec0;
      }
    } while (local_64[0] == 0);
    *param_1 = local_58[0];
    param_1[1] = local_58[0] + local_64[0];
    if (local_64[0] < 0) {
      local_68[0] = 0;
      uVar4 = FUN_180193b80(local_48,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\coded_stream.cc"
                            ,0x26d);
      local_64[1] = 2;
      uVar4 = FUN_180193d70(uVar4,"CHECK failed: (buffer_size) >= (0): ");
      FUN_180193ca0(local_68,uVar4);
      FUN_180193c40(local_48);
    }
    iVar1 = (int)param_1[3];
    if (0x7fffffff - local_64[0] < iVar1) {
      local_64[0] = iVar1 + -0x7fffffff + local_64[0];
      *(int *)((longlong)param_1 + 0x1c) = local_64[0];
      param_1[1] = param_1[1] - (longlong)local_64[0];
      *(undefined4 *)(param_1 + 3) = 0x7fffffff;
    }
    else {
      *(int *)(param_1 + 3) = iVar1 + local_64[0];
    }
    FUN_1801a6cc0(param_1);
    uVar4 = 1;
  }
  else {
    if (((int)param_1[6] <= (int)param_1[3] - *(int *)((longlong)param_1 + 0x2c)) &&
       ((int)param_1[6] != (int)param_1[5])) {
      FUN_1801a60c0(param_1);
    }
LAB_1801a6ec0:
    uVar4 = 0;
  }
  return uVar4;
}

