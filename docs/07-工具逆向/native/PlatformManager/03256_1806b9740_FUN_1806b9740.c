
void FUN_1806b9740(undefined8 *param_1)

{
  longlong *plVar1;
  char cVar2;
  undefined8 uVar3;
  longlong *plVar4;
  undefined8 *apuStackX_8 [4];
  
  *param_1 = &UNK_1807ede50;
  apuStackX_8[0] = param_1;
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,2,&UNK_1807edde8,&UNK_1807ede10,0x1b);
  }
  *param_1 = &UNK_1807e56a8;
  apuStackX_8[0] = param_1;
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
  plVar4 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(undefined8 *)(param_1[0x26] + 8) = param_1[0x26];
  param_1[0x27] = 0;
  if (plVar4 != (longlong *)param_1[0x26]) {
    do {
      plVar4 = (longlong *)*plVar4;
      __3_YAXPEAX_Z();
    } while (plVar4 != (longlong *)param_1[0x26]);
  }
  __3_YAXPEAX_Z(param_1[0x26]);
  DeleteCriticalSection(param_1 + 0x21);
  plVar1 = (longlong *)param_1[0x1f];
  plVar4 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(undefined8 *)(param_1[0x1f] + 8) = param_1[0x1f];
  param_1[0x20] = 0;
  if (plVar4 != (longlong *)param_1[0x1f]) {
    do {
      plVar4 = (longlong *)*plVar4;
      __3_YAXPEAX_Z();
    } while (plVar4 != (longlong *)param_1[0x1f]);
  }
  __3_YAXPEAX_Z(param_1[0x1f]);
  FUN_180745f44(param_1 + 0xb,0x20,5,FUN_180577d70);
  *param_1 = &UNK_1807edd80;
  *(undefined1 *)(param_1 + 9) = 1;
  FUN_1806b6c10(param_1);
  DeleteCriticalSection(param_1 + 4);
  FUN_1806b8b20(param_1 + 2,apuStackX_8,*(undefined8 *)param_1[2],(undefined8 *)param_1[2]);
                    /* WARNING: Could not recover jumptable at 0x000180652c14. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(param_1[2]);
  return;
}

