
void FUN_1800809e0(longlong param_1,double param_2)

{
  undefined8 uVar1;
  char cVar2;
  
  if (0.0 < param_2) {
    timeBeginPeriod(1);
    param_2 = param_2 + DAT_18023a6d0;
    cVar2 = FUN_18001dbc0(0);
    if (cVar2 != '\0') {
      uVar1 = FUN_18001db50();
      FUN_180015b40(uVar1,0,"[%s@%d] Wait %d","CDelayQueue::Wait",0xb2,(int)param_2);
    }
    FUN_1800da550(*(undefined8 *)(param_1 + 0x100),(longlong)(int)param_2);
    cVar2 = FUN_18001dbc0(0);
    if (cVar2 != '\0') {
      uVar1 = FUN_18001db50();
      FUN_180015b40(uVar1,0,"[%s@%d] Wait return","CDelayQueue::Wait",0xb4);
    }
    timeEndPeriod(1);
  }
  return;
}

