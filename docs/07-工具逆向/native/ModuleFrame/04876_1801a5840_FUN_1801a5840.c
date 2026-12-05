
void FUN_1801a5840(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  ulonglong *puVar1;
  byte *pbVar2;
  byte *pbVar3;
  byte bVar4;
  uint uVar5;
  ulonglong uVar6;
  int iVar7;
  longlong *plVar8;
  
  plVar8 = *(longlong **)(param_1 + 8);
  uVar6 = plVar8[2];
  uVar5 = (uint)uVar6;
  if (*(int *)(param_2 + 0x10) < 5) {
    FUN_1801a72e0(param_2,uVar6 & 0xffffffff,param_3,param_4,0);
  }
  else {
    pbVar2 = *(byte **)(param_2 + 8);
    pbVar3 = pbVar2;
    while (bVar4 = (byte)uVar6, 0x7f < uVar5) {
      uVar6 = uVar6 >> 7 & 0x1ffffff;
      *pbVar3 = bVar4 | 0x80;
      pbVar3 = pbVar3 + 1;
      uVar5 = (uint)uVar6;
    }
    *pbVar3 = bVar4;
    iVar7 = ((int)pbVar3 - (int)pbVar2) + 1;
    *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + (longlong)iVar7;
    *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) - iVar7;
  }
  puVar1 = (ulonglong *)(plVar8 + 2);
  if (0xf < (ulonglong)plVar8[3]) {
    plVar8 = (longlong *)*plVar8;
  }
  if (*(char *)(param_2 + 0x19) == '\0') {
    FUN_1801a71c0(param_2,plVar8,*puVar1 & 0xffffffff);
    return;
  }
  FUN_1801a7070();
  return;
}

