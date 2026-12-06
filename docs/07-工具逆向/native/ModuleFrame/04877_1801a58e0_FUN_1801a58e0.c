
int FUN_1801a58e0(longlong *param_1)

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
        iVar2 = FUN_18019def0(*(undefined8 *)(lVar1 + 8 + lVar5));
        iVar3 = iVar3 + 0x20;
LAB_1801a595c:
        iVar3 = iVar3 + iVar2;
      }
      else if (iVar2 == 4) {
        iVar2 = FUN_1801a58e0(*(undefined8 *)(lVar1 + 8 + lVar5));
        iVar3 = iVar3 + 8;
        goto LAB_1801a595c;
      }
      plVar6 = (longlong *)*param_1;
      iVar4 = iVar4 + 1;
      lVar5 = lVar5 + 0x10;
    } while ((ulonglong)(longlong)iVar4 < (ulonglong)(plVar6[1] - *plVar6 >> 4));
  }
  return iVar3;
}

