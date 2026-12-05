
int FUN_1806f7190(longlong *param_1)

{
  longlong lVar1;
  int iVar2;
  int iVar3;
  int iVar4;
  longlong lVar5;
  longlong *plVar6;
  
  plVar6 = (longlong *)*param_1;
  if (plVar6 == (longlong *)0x0) {
    return 0;
  }
  iVar4 = 0;
  iVar3 = ((int)plVar6[1] - (int)*plVar6 & 0xfffffff0U) + 0x18;
  if (plVar6[1] - *plVar6 >> 4 != 0) {
    lVar5 = 0;
    do {
      lVar1 = *plVar6;
      iVar2 = *(int *)(lVar1 + 4 + lVar5);
      if (iVar2 == 3) {
        iVar2 = func_0x0001806ef6c0(*(undefined8 *)(lVar1 + 8 + lVar5));
        iVar3 = iVar3 + 0x20;
code_r0x0001806f720c:
        iVar3 = iVar3 + iVar2;
      }
      else if (iVar2 == 4) {
        iVar2 = FUN_1806f7190(*(undefined8 *)(lVar1 + 8 + lVar5));
        iVar3 = iVar3 + 8;
        goto code_r0x0001806f720c;
      }
      plVar6 = (longlong *)*param_1;
      iVar4 = iVar4 + 1;
      lVar5 = lVar5 + 0x10;
    } while ((ulonglong)(longlong)iVar4 < (ulonglong)(plVar6[1] - *plVar6 >> 4));
  }
  return iVar3;
}

