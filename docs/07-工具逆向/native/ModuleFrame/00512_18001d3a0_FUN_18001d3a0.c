
void FUN_18001d3a0(undefined8 *param_1,longlong param_2)

{
  ulonglong uVar1;
  char *pcVar2;
  undefined8 *puVar3;
  longlong lVar4;
  undefined4 uVar5;
  char *pcVar6;
  char *pcVar7;
  undefined4 in_XMM0_Da;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  longlong local_res8;
  longlong local_res10;
  undefined4 local_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined8 local_38;
  
  pcVar7 = (char *)*param_1;
  pcVar2 = pcVar7 + param_1[1];
  local_res8 = param_2;
  do {
    if (pcVar7 == pcVar2) {
      return;
    }
    pcVar6 = pcVar7;
    if (*pcVar7 != '{') {
      pcVar6 = memchr(pcVar7,0x7b,(longlong)pcVar2 - (longlong)pcVar7);
      if (pcVar6 == (char *)0x0) {
        if (pcVar7 == pcVar2) {
          return;
        }
        FUN_180015cd0(&local_res8,pcVar7,pcVar2);
        return;
      }
      in_XMM0_Da = extraout_XMM0_Da;
      if (pcVar7 != pcVar6) {
        in_XMM0_Da = FUN_180015cd0(&local_res8,pcVar7,pcVar6);
      }
    }
    pcVar6 = pcVar6 + 1;
    if (pcVar6 == pcVar2) {
      pcVar7 = "invalid format string";
      goto LAB_18001d52f;
    }
    if (*pcVar6 == '}') {
      uVar5 = FUN_1800170d0(param_2);
      FUN_180017280(param_2,&local_48,uVar5);
      *(undefined4 *)(param_2 + 0x48) = local_48;
      *(undefined4 *)(param_2 + 0x4c) = uStack_44;
      *(undefined4 *)(param_2 + 0x50) = uStack_40;
      *(undefined4 *)(param_2 + 0x54) = uStack_3c;
      *(undefined8 *)(param_2 + 0x58) = local_38;
      in_XMM0_Da = FUN_180016310(param_2,pcVar6);
    }
    else if (*pcVar6 == '{') {
      puVar3 = *(undefined8 **)(param_2 + 0x18);
      lVar4 = puVar3[2];
      uVar1 = lVar4 + 1;
      if ((ulonglong)puVar3[3] < uVar1) {
        (**(code **)*puVar3)(puVar3,uVar1);
      }
      puVar3[2] = uVar1;
      memmove((void *)(lVar4 + puVar3[1]),pcVar6,1);
      *(undefined8 **)(param_2 + 0x18) = puVar3;
      in_XMM0_Da = extraout_XMM0_Da_00;
    }
    else {
      local_res10 = param_2;
      pcVar6 = (char *)FUN_1800160e0(pcVar6,pcVar2,&local_res10);
      if (pcVar6 == pcVar2) {
LAB_18001d51f:
        pcVar7 = "missing \'}\' in format string";
        in_XMM0_Da = extraout_XMM0_Da_01;
LAB_18001d52f:
        FUN_18001d320(in_XMM0_Da,pcVar7);
        return;
      }
      if (*pcVar6 == '}') {
        in_XMM0_Da = FUN_180016310(param_2,pcVar6);
      }
      else {
        if (*pcVar6 != ':') goto LAB_18001d51f;
        pcVar6 = (char *)FUN_18001d0c0(param_2,pcVar6 + 1,pcVar2);
        in_XMM0_Da = extraout_XMM0_Da_02;
        if ((pcVar6 == pcVar2) || (*pcVar6 != '}')) {
          pcVar7 = "unknown format specifier";
          goto LAB_18001d52f;
        }
      }
    }
    pcVar7 = pcVar6 + 1;
  } while( true );
}

