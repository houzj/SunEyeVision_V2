
longlong FUN_180025b50(undefined8 param_1,longlong param_2,longlong param_3)

{
  short sVar1;
  short sVar2;
  short *psVar3;
  longlong lVar4;
  ulonglong uVar5;
  longlong *plVar6;
  ulonglong uVar7;
  
  if (*(int *)(*(longlong *)(param_2 + 8) + 0x4c) != -1) {
    uVar5 = 0;
    uVar7 = *(longlong *)(param_2 + 0x20) - *(longlong *)(param_2 + 0x18) >> 3;
    if (uVar7 != 0) {
      plVar6 = *(longlong **)(param_2 + 0x18);
      do {
        psVar3 = *(short **)(*plVar6 + 8);
        lVar4 = param_3 - (longlong)psVar3;
        do {
          sVar1 = *psVar3;
          sVar2 = *(short *)((longlong)psVar3 + lVar4);
          if (sVar1 != sVar2) break;
          psVar3 = psVar3 + 1;
        } while (sVar2 != 0);
        if (sVar1 == sVar2) {
          return (*(longlong **)(param_2 + 0x18))[uVar5];
        }
        uVar5 = uVar5 + 1;
        plVar6 = plVar6 + 1;
      } while (uVar5 < uVar7);
    }
  }
  return 0;
}

