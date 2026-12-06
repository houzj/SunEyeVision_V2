
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 thunk_FUN_1801a5e10(longlong *param_1,void *param_2,int param_3)

{
  longlong *plVar1;
  bool bVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  int iVar6;
  longlong *plVar7;
  size_t _Size;
  bool bVar8;
  undefined1 auStack_f8 [32];
  undefined1 uStack_d8;
  undefined1 auStack_d7 [3];
  int aiStack_d4 [3];
  longlong alStack_c8 [2];
  undefined1 auStack_b8 [56];
  undefined1 auStack_80 [56];
  ulonglong uStack_48;
  
  alStack_c8[1] = 0xfffffffffffffffe;
  uStack_48 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  bVar2 = false;
  aiStack_d4[1] = 0;
  iVar6 = (int)param_1[1] - (int)*param_1;
  bVar8 = SBORROW4(iVar6,param_3);
  iVar4 = iVar6 - param_3;
  while( true ) {
    if (bVar8 == iVar4 < 0) {
      memcpy(param_2,(void *)*param_1,(longlong)param_3);
      *param_1 = *param_1 + (longlong)param_3;
      return 1;
    }
    _Size = (size_t)iVar6;
    memcpy(param_2,(void *)*param_1,_Size);
    param_2 = (void *)((longlong)param_2 + _Size);
    param_3 = param_3 - iVar6;
    *param_1 = *param_1 + _Size;
    if ((0 < *(int *)((longlong)param_1 + 0x2c)) || (0 < *(int *)((longlong)param_1 + 0x1c))) break;
    plVar7 = param_1 + 5;
    if ((int)param_1[3] == (int)*plVar7) break;
    if ((-1 < *(int *)((longlong)param_1 + 0x34)) &&
       (*(int *)((longlong)param_1 + 0x34) <= (int)param_1[3])) {
      auStack_d7[0] = 0;
      uVar5 = FUN_180193b80(auStack_b8,1,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\coded_stream.cc"
                            ,0x25c);
      uVar5 = FUN_180193d70(uVar5,
                            "Reading dangerously large protocol message.  If the message turns out to be larger than "
                           );
      uVar5 = FUN_180193ce0(uVar5,(int)param_1[6]);
      uVar5 = FUN_180193d70(uVar5,
                            " bytes, parsing will be halted for security reasons.  To increase the limit (or to disable these warnings), see CodedInputStream::SetTotalBytesLimit() in google/protobuf/io/coded_stream.h."
                           );
      FUN_180193ca0(auStack_d7,uVar5);
      FUN_180193c40(auStack_b8);
      *(undefined4 *)((longlong)param_1 + 0x34) = 0xfffffffe;
    }
    plVar1 = (longlong *)param_1[2];
    do {
      cVar3 = (**(code **)(*plVar1 + 8))(plVar1,alStack_c8,aiStack_d4);
      if (cVar3 == '\0') {
        *param_1 = 0;
        param_1[1] = 0;
        return 0;
      }
    } while (aiStack_d4[0] == 0);
    *param_1 = alStack_c8[0];
    param_1[1] = alStack_c8[0] + aiStack_d4[0];
    if (aiStack_d4[0] < 0) {
      uStack_d8 = 0;
      uVar5 = FUN_180193b80(auStack_80,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\coded_stream.cc"
                            ,0x26d);
      bVar2 = true;
      aiStack_d4[1] = 2;
      uVar5 = FUN_180193d70(uVar5,"CHECK failed: (buffer_size) >= (0): ");
      FUN_180193ca0(&uStack_d8,uVar5);
    }
    if (bVar2) {
      bVar2 = false;
      FUN_180193c40(auStack_80);
    }
    iVar4 = (int)param_1[3];
    if (0x7fffffff - aiStack_d4[0] < iVar4) {
      iVar4 = iVar4 + -0x7fffffff + aiStack_d4[0];
      *(int *)((longlong)param_1 + 0x1c) = iVar4;
      param_1[1] = param_1[1] - (longlong)iVar4;
      *(undefined4 *)(param_1 + 3) = 0x7fffffff;
    }
    else {
      *(int *)(param_1 + 3) = iVar4 + aiStack_d4[0];
    }
    param_1[1] = param_1[1] + (longlong)*(int *)((longlong)param_1 + 0x2c);
    if ((int)param_1[6] < (int)*plVar7) {
      plVar7 = param_1 + 6;
    }
    if ((int)*plVar7 < (int)param_1[3]) {
      iVar4 = (int)param_1[3] - (int)*plVar7;
      *(int *)((longlong)param_1 + 0x2c) = iVar4;
      param_1[1] = param_1[1] - (longlong)iVar4;
    }
    else {
      *(undefined4 *)((longlong)param_1 + 0x2c) = 0;
    }
    iVar6 = (int)param_1[1] - (int)*param_1;
    bVar8 = SBORROW4(iVar6,param_3);
    iVar4 = iVar6 - param_3;
  }
  if (((int)param_1[6] <= (int)param_1[3] - *(int *)((longlong)param_1 + 0x2c)) &&
     ((int)param_1[6] != (int)param_1[5])) {
    FUN_1801a60c0(param_1);
  }
  return 0;
}

