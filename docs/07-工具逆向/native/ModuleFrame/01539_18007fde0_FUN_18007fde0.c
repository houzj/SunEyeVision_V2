
undefined8 FUN_18007fde0(longlong param_1)

{
  char cVar1;
  BOOL BVar2;
  undefined8 uVar3;
  LARGE_INTEGER local_res8 [4];
  
  BVar2 = QueryPerformanceFrequency(local_res8);
  if (BVar2 == 0) {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      FUN_180015b40(uVar3,4,"[%s@%d] Get frequency fail","CDelayQueue::Init",0x27);
    }
  }
  else {
    *(LARGE_INTEGER *)(param_1 + 0xf0) = local_res8[0];
  }
  uVar3 = FUN_1800811f0(param_1);
  *(undefined8 *)(param_1 + 0x100) = uVar3;
  uVar3 = FUN_1800811f0(param_1);
  *(undefined8 *)(param_1 + 0x108) = uVar3;
  return 1;
}

