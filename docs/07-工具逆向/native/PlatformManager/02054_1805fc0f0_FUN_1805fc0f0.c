
bool FUN_1805fc0f0(uint *param_1,uint *param_2)

{
  ushort uVar1;
  undefined1 uVar2;
  char cVar3;
  longlong *plVar4;
  ushort uVar5;
  uint uVar6;
  ulonglong uVar7;
  double dVar8;
  double dVar9;
  undefined1 auStackX_8 [8];
  
  uVar1 = *(ushort *)((longlong)param_1 + 0xe);
  if ((((byte)uVar1 ^ (byte)*(ushort *)((longlong)param_2 + 0xe)) & 7) != 0) {
    return false;
  }
  uVar5 = uVar1 & 7;
  if (uVar5 == 3) {
    if (*param_1 != *param_2) {
      return false;
    }
    uVar7 = *(ulonglong *)(param_1 + 2) & 0xffffffffffff;
    if (uVar7 != (ulonglong)*param_1 * 0x20 + uVar7) {
      do {
        plVar4 = (longlong *)FUN_1805fba80(param_2,auStackX_8,uVar7);
        if (*plVar4 == (ulonglong)*param_2 * 0x20 + (*(ulonglong *)(param_2 + 2) & 0xffffffffffff))
        {
          return false;
        }
        cVar3 = FUN_1805fc0f0(uVar7 + 0x10,*plVar4 + 0x10);
        if (cVar3 == '\0') {
          return false;
        }
        uVar7 = uVar7 + 0x20;
      } while (uVar7 != (ulonglong)*param_1 * 0x20 + (*(ulonglong *)(param_1 + 2) & 0xffffffffffff))
      ;
    }
  }
  else if (uVar5 == 4) {
    if (*param_1 != *param_2) {
      return false;
    }
    uVar7 = 0;
    if (*param_1 != 0) {
      do {
        cVar3 = FUN_1805fc0f0((*(ulonglong *)(param_1 + 2) & 0xffffffffffff) + uVar7 * 0x10,
                              (*(ulonglong *)(param_2 + 2) & 0xffffffffffff) + uVar7 * 0x10);
        if (cVar3 == '\0') {
          return false;
        }
        uVar6 = (int)uVar7 + 1;
        uVar7 = (ulonglong)uVar6;
      } while (uVar6 < *param_1);
    }
  }
  else {
    if (uVar5 == 5) {
      uVar2 = FUN_1805fbd10(param_1,param_2);
      return (bool)uVar2;
    }
    if (uVar5 == 6) {
      if (((uVar1 >> 9 & 1) == 0) && ((*(ushort *)((longlong)param_2 + 0xe) >> 9 & 1) == 0)) {
        return *(longlong *)param_1 == *(longlong *)param_2;
      }
      dVar8 = (double)func_0x0001805fc2a0(param_1);
      dVar9 = (double)func_0x0001805fc2a0(param_2);
      if ((dVar9 <= dVar8) && (dVar8 <= dVar9)) {
        return true;
      }
      return false;
    }
  }
  return true;
}

