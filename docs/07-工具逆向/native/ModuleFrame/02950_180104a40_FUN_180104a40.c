
void FUN_180104a40(longlong *param_1)

{
  longlong *plVar1;
  int iVar2;
  byte *pbVar3;
  
  pbVar3 = (byte *)param_1[0x13];
  plVar1 = param_1 + 0x14;
  *(int *)plVar1 = 1;
  *(undefined4 *)(param_1 + 6) = 1;
  while (((uint)(int)(char)*pbVar3 >> 7 & 1) == 0) {
    iVar2 = isspace((uint)*pbVar3);
    if (iVar2 == 0) break;
    if ((plVar1 != (longlong *)0x0) && (*pbVar3 == 10)) {
      *(int *)plVar1 = (int)*plVar1 + 1;
    }
    pbVar3 = pbVar3 + 1;
  }
  *(undefined1 *)(param_1 + 0xd) = 0;
  if (((*pbVar3 == 0xef) && (pbVar3[1] == 0xbb)) && (pbVar3[2] == 0xbf)) {
    *(undefined1 *)(param_1 + 0xd) = 1;
    pbVar3 = pbVar3 + 3;
  }
  if (*pbVar3 == 0) {
    FUN_180104930(param_1,0xd,0,0);
    return;
  }
                    /* WARNING: Could not recover jumptable at 0x000180104af5. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0x80))(param_1,pbVar3,0,plVar1);
  return;
}

