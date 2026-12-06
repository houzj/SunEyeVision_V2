
undefined * Catch_All_1801ec356(undefined8 param_1,longlong param_2)

{
  undefined8 uVar1;
  char cVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  
  cVar2 = FUN_18001dbc0(4);
  uVar1 = *(undefined8 *)(param_2 + 0x80);
  if (cVar2 != '\0') {
    uVar3 = FUN_18003f800(uVar1);
    uVar4 = FUN_18001db50();
    FUN_180015b40(uVar4,4,"[%s@%d] Allocate memory pool for thread[%d] failed",
                  "CConcurrentWorkThread::Start",0x45,uVar3);
  }
  FUN_18003f670(uVar1);
  *(undefined1 *)(param_2 + 0x80) = 0;
  return &DAT_18003f64e;
}

