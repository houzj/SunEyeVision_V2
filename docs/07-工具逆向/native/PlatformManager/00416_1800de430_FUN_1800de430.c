
void FUN_1800de430(undefined8 param_1,undefined8 param_2,ulonglong param_3,longlong param_4)

{
  ulonglong uVar1;
  longlong unaff_R13;
  
  func_0x00018010a819();
  param_3 = ~param_3;
  func_0x0001800de595();
  LOCK();
  uVar1 = *(ulonglong *)(param_4 + 0x19);
  *(ulonglong *)(param_4 + 0x19) = param_3;
  UNLOCK();
  func_0x0001800de637(0x2f71,param_2,uVar1);
  do {
    func_0x0001800de077(unaff_R13 + 0x4ec3);
  } while( true );
}

