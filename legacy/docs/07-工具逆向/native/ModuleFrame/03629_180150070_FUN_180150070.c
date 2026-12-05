
void FUN_180150070(undefined8 *param_1,longlong param_2)

{
  short *psVar1;
  undefined4 uVar2;
  short *psVar3;
  char *pcVar4;
  short *psVar5;
  undefined4 in_XMM0_Da;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  longlong local_res8;
  longlong local_res10;
  undefined4 local_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined8 local_18;
  
  psVar3 = (short *)*param_1;
  psVar1 = psVar3 + param_1[1];
  local_res8 = param_2;
  if (psVar3 != psVar1) {
    while( true ) {
      psVar5 = psVar3;
      if (*psVar3 != 0x7b) {
        while (*psVar5 != 0x7b) {
          psVar5 = psVar5 + 1;
          if (psVar5 == psVar1) {
            if (psVar3 == psVar1) {
              return;
            }
            FUN_180149870(&local_res8,psVar3,psVar1);
            return;
          }
        }
        if (psVar3 != psVar5) {
          in_XMM0_Da = FUN_180149870(&local_res8,psVar3,psVar5);
        }
      }
      psVar3 = psVar5 + 1;
      if (psVar3 == psVar1) break;
      if ((char)*psVar3 == '}') {
        uVar2 = FUN_1800170d0(param_2);
        FUN_180017280(param_2,&local_28,uVar2);
        *(undefined4 *)(param_2 + 0x48) = local_28;
        *(undefined4 *)(param_2 + 0x4c) = uStack_24;
        *(undefined4 *)(param_2 + 0x50) = uStack_20;
        *(undefined4 *)(param_2 + 0x54) = uStack_1c;
        *(undefined8 *)(param_2 + 0x58) = local_18;
        in_XMM0_Da = FUN_180149e90(param_2,psVar3);
      }
      else if (*psVar3 == 0x7b) {
        in_XMM0_Da = FUN_1801499d0(param_2,psVar3,psVar5 + 2);
      }
      else {
        local_res10 = param_2;
        psVar3 = (short *)FUN_180149c40(psVar3,psVar1,&local_res10);
        if (psVar3 == psVar1) {
LAB_1801501d5:
          pcVar4 = "missing \'}\' in format string";
          in_XMM0_Da = extraout_XMM0_Da;
          goto LAB_1801501e5;
        }
        if (*psVar3 == 0x7d) {
          in_XMM0_Da = FUN_180149e90(param_2,psVar3);
        }
        else {
          if (*psVar3 != 0x3a) goto LAB_1801501d5;
          psVar3 = (short *)FUN_18014feb0(param_2,psVar3 + 1,psVar1);
          in_XMM0_Da = extraout_XMM0_Da_00;
          if ((psVar3 == psVar1) || (*psVar3 != 0x7d)) {
            pcVar4 = "unknown format specifier";
            goto LAB_1801501e5;
          }
        }
      }
      psVar3 = psVar3 + 1;
      if (psVar3 == psVar1) {
        return;
      }
    }
    pcVar4 = "invalid format string";
LAB_1801501e5:
    FUN_18001d320(in_XMM0_Da,pcVar4);
  }
  return;
}

