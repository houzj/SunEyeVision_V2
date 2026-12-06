
void FUN_180757520(void)

{
  longlong *plVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  longlong lVar4;
  undefined8 *puStack_30;
  
  FUN_180660de0();
  lVar4 = 0;
  func_0x0001807464e2(0);
  puVar2 = *(undefined8 **)(lVar4 + 0x40);
  *puVar2 = &UNK_1807e56a8;
  puStack_30 = puVar2;
  FUN_18059f090(puVar2 + 0x40);
  __3_YAXPEAX_Z(puVar2[0x40]);
  DeleteCriticalSection(puVar2 + 0x3b);
  if (0xf < (ulonglong)puVar2[0x39]) {
    __3_YAXPEAX_Z(puVar2[0x36]);
  }
  puVar2[0x39] = 0xf;
  puVar2[0x38] = 0;
  *(undefined1 *)(puVar2 + 0x36) = 0;
  DeleteCriticalSection(puVar2 + 0x2f);
  FUN_18059fa80(puVar2 + 0x2d);
  __3_YAXPEAX_Z(puVar2[0x2d]);
  DeleteCriticalSection(puVar2 + 0x28);
  plVar1 = (longlong *)puVar2[0x26];
  plVar3 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(undefined8 *)(puVar2[0x26] + 8) = puVar2[0x26];
  puVar2[0x27] = 0;
  if (plVar3 != (longlong *)puVar2[0x26]) {
    do {
      plVar3 = (longlong *)*plVar3;
      __3_YAXPEAX_Z();
    } while (plVar3 != (longlong *)puVar2[0x26]);
  }
  __3_YAXPEAX_Z(puVar2[0x26]);
  DeleteCriticalSection(puVar2 + 0x21);
  plVar1 = (longlong *)puVar2[0x1f];
  plVar3 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(undefined8 *)(puVar2[0x1f] + 8) = puVar2[0x1f];
  puVar2[0x20] = 0;
  if (plVar3 != (longlong *)puVar2[0x1f]) {
    do {
      plVar3 = (longlong *)*plVar3;
      __3_YAXPEAX_Z();
    } while (plVar3 != (longlong *)puVar2[0x1f]);
  }
  __3_YAXPEAX_Z(puVar2[0x1f]);
  FUN_180745f44(puVar2 + 0xb,0x20,5,FUN_180577d70);
  *puVar2 = &UNK_1807edd80;
  *(undefined1 *)(puVar2 + 9) = 1;
  FUN_1806b6c10(puVar2);
  DeleteCriticalSection(puVar2 + 4);
  FUN_1806b8b20(puVar2 + 2,&puStack_30,*(undefined8 *)puVar2[2],(undefined8 *)puVar2[2]);
                    /* WARNING: Could not recover jumptable at 0x000180652c14. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(puVar2[2]);
  return;
}

