
void FUN_1806510f0(undefined8 *param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  
  *param_1 = &UNK_1807e4b38;
  FUN_1805da610();
  DeleteCriticalSection(param_1 + 0x4e);
  plVar1 = (longlong *)param_1[0x4c];
  plVar2 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(undefined8 *)(param_1[0x4c] + 8) = param_1[0x4c];
  param_1[0x4d] = 0;
  if (plVar2 != (longlong *)param_1[0x4c]) {
    do {
      plVar2 = (longlong *)*plVar2;
      __3_YAXPEAX_Z();
    } while (plVar2 != (longlong *)param_1[0x4c]);
  }
  __3_YAXPEAX_Z(param_1[0x4c]);
  plVar1 = (longlong *)param_1[0x4a];
  plVar2 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(undefined8 *)(param_1[0x4a] + 8) = param_1[0x4a];
  param_1[0x4b] = 0;
  if (plVar2 != (longlong *)param_1[0x4a]) {
    do {
      plVar2 = (longlong *)*plVar2;
      __3_YAXPEAX_Z();
    } while (plVar2 != (longlong *)param_1[0x4a]);
  }
  __3_YAXPEAX_Z(param_1[0x4a]);
  plVar1 = (longlong *)param_1[0x48];
  plVar2 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(undefined8 *)(param_1[0x48] + 8) = param_1[0x48];
  param_1[0x49] = 0;
  if (plVar2 != (longlong *)param_1[0x48]) {
    do {
      plVar2 = (longlong *)*plVar2;
      __3_YAXPEAX_Z();
    } while (plVar2 != (longlong *)param_1[0x48]);
  }
  __3_YAXPEAX_Z(param_1[0x48]);
  DeleteCriticalSection(param_1 + 0x43);
  *param_1 = &UNK_1807e56a8;
  FUN_18059f090(param_1 + 0x40);
  __3_YAXPEAX_Z(param_1[0x40]);
  DeleteCriticalSection(param_1 + 0x3b);
  if (0xf < (ulonglong)param_1[0x39]) {
    __3_YAXPEAX_Z(param_1[0x36]);
  }
  param_1[0x39] = 0xf;
  param_1[0x38] = 0;
  *(undefined1 *)(param_1 + 0x36) = 0;
  DeleteCriticalSection(param_1 + 0x2f);
  FUN_18059fa80(param_1 + 0x2d);
  __3_YAXPEAX_Z(param_1[0x2d]);
  DeleteCriticalSection(param_1 + 0x28);
  plVar1 = (longlong *)param_1[0x26];
  plVar2 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(undefined8 *)(param_1[0x26] + 8) = param_1[0x26];
  param_1[0x27] = 0;
  if (plVar2 != (longlong *)param_1[0x26]) {
    do {
      plVar2 = (longlong *)*plVar2;
      __3_YAXPEAX_Z();
    } while (plVar2 != (longlong *)param_1[0x26]);
  }
  __3_YAXPEAX_Z(param_1[0x26]);
  DeleteCriticalSection(param_1 + 0x21);
  plVar1 = (longlong *)param_1[0x1f];
  plVar2 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(undefined8 *)(param_1[0x1f] + 8) = param_1[0x1f];
  param_1[0x20] = 0;
  if (plVar2 != (longlong *)param_1[0x1f]) {
    do {
      plVar2 = (longlong *)*plVar2;
      __3_YAXPEAX_Z();
    } while (plVar2 != (longlong *)param_1[0x1f]);
  }
  __3_YAXPEAX_Z(param_1[0x1f]);
  FUN_180745f44(param_1 + 0xb,0x20,5,FUN_180577d70);
  *param_1 = &UNK_1807edd80;
  *(undefined1 *)(param_1 + 9) = 1;
  FUN_1806b6c10(param_1);
  DeleteCriticalSection(param_1 + 4);
  FUN_1806b8b20(param_1 + 2,&stack0x00000008,*(undefined8 *)param_1[2],(undefined8 *)param_1[2]);
                    /* WARNING: Could not recover jumptable at 0x000180652c14. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(param_1[2]);
  return;
}

