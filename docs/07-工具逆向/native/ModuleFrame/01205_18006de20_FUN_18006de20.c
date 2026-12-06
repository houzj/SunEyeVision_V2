
void FUN_18006de20(longlong param_1)

{
  int *piVar1;
  char cVar2;
  undefined8 uVar3;
  
  LOCK();
  piVar1 = (int *)(param_1 + 0x3f8);
  *piVar1 = *piVar1 + -1;
  UNLOCK();
  if (*piVar1 == 0) {
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      uVar3 = FUN_18001db50();
      FUN_180015b40(uVar3,2,"[%s@%d] all procedure finish",
                    "CControlDelegate::DecrementProcedureCount",0x2050);
    }
    if (PTR_FUN_1802a6258 != (undefined *)0x0) {
      (*(code *)PTR_FUN_1802a6258)(0x12,&DAT_18021cf35,DAT_1802b2180);
      return;
    }
  }
  return;
}

