
longlong * FUN_18019a1c0(longlong param_1,longlong param_2)

{
  longlong *plVar1;
  longlong lVar2;
  longlong *plVar3;
  ulonglong uVar4;
  
  plVar1 = (longlong *)FUN_18019daa0();
  lVar2 = (longlong)*(int *)(param_1 + 0x38);
  if (*(int *)(param_1 + 0x38) != -1) {
    if (*(int *)(param_1 + 0x30) == -1) {
      if ((*(byte *)(lVar2 + param_2) & 1) == 0) {
        uVar4 = *(ulonglong *)(lVar2 + param_2) & 0xfffffffffffffffe;
      }
      else {
        uVar4 = *(ulonglong *)((*(ulonglong *)(lVar2 + param_2) & 0xfffffffffffffffe) + 8);
      }
    }
    else {
      uVar4 = *(ulonglong *)(lVar2 + param_2);
    }
    if ((uVar4 != 0) && (plVar1 != (longlong *)0x0)) {
      plVar3 = (longlong *)(**(code **)(*plVar1 + 0x18))(plVar1);
      (**(code **)(*plVar3 + 0x80))(plVar3,plVar1);
      return plVar3;
    }
  }
  return plVar1;
}

