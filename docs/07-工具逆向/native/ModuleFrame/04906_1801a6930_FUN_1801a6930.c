
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1801a6930(longlong *param_1,ulonglong *param_2)

{
  byte bVar1;
  longlong *plVar2;
  int iVar3;
  uint uVar4;
  byte *pbVar5;
  undefined8 uVar6;
  ulonglong uVar7;
  longlong *plVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  undefined1 auStack_f8 [32];
  undefined1 local_d8;
  undefined1 local_d7 [3];
  int local_d4 [3];
  longlong local_c8 [2];
  undefined1 local_b8 [56];
  undefined1 local_80 [56];
  byte *local_48;
  
  local_c8[1] = 0xfffffffffffffffe;
  pbVar5 = (byte *)(DAT_1802a6230 ^ (ulonglong)auStack_f8);
  uVar7 = 0;
  local_d4[1] = 0;
  uVar9 = uVar7;
  uVar10 = uVar7;
  local_48 = pbVar5;
  do {
    if ((int)uVar9 == 0x46) {
LAB_1801a6b96:
      return (ulonglong)pbVar5 & 0xffffffffffffff00;
    }
    if (*param_1 == param_1[1]) {
      do {
        if ((0 < *(int *)((longlong)param_1 + 0x2c)) || (0 < *(int *)((longlong)param_1 + 0x1c))) {
LAB_1801a6b72:
          uVar4 = (int)param_1[3] - *(int *)((longlong)param_1 + 0x2c);
          pbVar5 = (byte *)(ulonglong)uVar4;
          if (((int)param_1[6] <= (int)uVar4) && ((int)param_1[6] != (int)param_1[5])) {
            pbVar5 = (byte *)FUN_1801a60c0(param_1);
          }
          goto LAB_1801a6b96;
        }
        plVar8 = param_1 + 5;
        if ((int)param_1[3] == (int)*plVar8) goto LAB_1801a6b72;
        if ((-1 < *(int *)((longlong)param_1 + 0x34)) &&
           (*(int *)((longlong)param_1 + 0x34) <= (int)param_1[3])) {
          local_d7[0] = 0;
          uVar6 = FUN_180193b80(local_b8,1,
                                "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\coded_stream.cc"
                                ,0x25c);
          uVar6 = FUN_180193d70(uVar6,
                                "Reading dangerously large protocol message.  If the message turns out to be larger than "
                               );
          uVar6 = FUN_180193ce0(uVar6,(int)param_1[6]);
          uVar6 = FUN_180193d70(uVar6,
                                " bytes, parsing will be halted for security reasons.  To increase the limit (or to disable these warnings), see CodedInputStream::SetTotalBytesLimit() in google/protobuf/io/coded_stream.h."
                               );
          FUN_180193ca0(local_d7,uVar6);
          FUN_180193c40(local_b8);
          *(undefined4 *)((longlong)param_1 + 0x34) = 0xfffffffe;
        }
        plVar2 = (longlong *)param_1[2];
        do {
          pbVar5 = (byte *)(**(code **)(*plVar2 + 8))(plVar2,local_c8,local_d4);
          if ((char)pbVar5 == '\0') {
            *param_1 = 0;
            param_1[1] = 0;
            goto LAB_1801a6b96;
          }
        } while (local_d4[0] == 0);
        *param_1 = local_c8[0];
        param_1[1] = local_c8[0] + local_d4[0];
        if (local_d4[0] < 0) {
          local_d8 = 0;
          uVar6 = FUN_180193b80(local_80,3,
                                "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\coded_stream.cc"
                                ,0x26d);
          uVar7 = 2;
          local_d4[1] = 2;
          uVar6 = FUN_180193d70(uVar6,"CHECK failed: (buffer_size) >= (0): ");
          FUN_180193ca0(&local_d8,uVar6);
        }
        if (uVar7 != 0) {
          uVar7 = 0;
          FUN_180193c40(local_80);
        }
        iVar3 = (int)param_1[3];
        if (0x7fffffff - local_d4[0] < iVar3) {
          iVar3 = iVar3 + -0x7fffffff + local_d4[0];
          *(int *)((longlong)param_1 + 0x1c) = iVar3;
          param_1[1] = param_1[1] - (longlong)iVar3;
          *(undefined4 *)(param_1 + 3) = 0x7fffffff;
        }
        else {
          *(int *)(param_1 + 3) = iVar3 + local_d4[0];
        }
        param_1[1] = param_1[1] + (longlong)*(int *)((longlong)param_1 + 0x2c);
        if ((int)param_1[6] < (int)*plVar8) {
          plVar8 = param_1 + 6;
        }
        if ((int)*plVar8 < (int)param_1[3]) {
          iVar3 = (int)param_1[3] - (int)*plVar8;
          *(int *)((longlong)param_1 + 0x2c) = iVar3;
          param_1[1] = param_1[1] - (longlong)iVar3;
        }
        else {
          *(undefined4 *)((longlong)param_1 + 0x2c) = 0;
        }
      } while (*param_1 == param_1[1]);
    }
    bVar1 = *(byte *)*param_1;
    uVar10 = uVar10 | (ulonglong)(bVar1 & 0x7f) << ((byte)uVar9 & 0x3f);
    pbVar5 = (byte *)*param_1 + 1;
    *param_1 = (longlong)pbVar5;
    uVar9 = (ulonglong)((int)uVar9 + 7);
    if (-1 < (char)bVar1) {
      *param_2 = uVar10;
      return CONCAT71((int7)((ulonglong)pbVar5 >> 8),1);
    }
  } while( true );
}

