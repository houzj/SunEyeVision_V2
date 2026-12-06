
longlong FUN_180081150(longlong param_1,int param_2)

{
  char cVar1;
  BOOL BVar2;
  undefined8 uVar3;
  LARGE_INTEGER local_res18 [2];
  
  BVar2 = QueryPerformanceCounter(local_res18);
  if (BVar2 != 0) {
    return (longlong)
           ((double)*(longlong *)(param_1 + 0xf0) * ((double)param_2 / DAT_18023a738) +
           (double)local_res18[0].QuadPart);
  }
  cVar1 = FUN_18001dbc0(4);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    FUN_180015b40(uVar3,4,"[%s@%d] Get counter fail","CDelayQueue::CalTargetTime",0x137);
  }
  return 0;
}

