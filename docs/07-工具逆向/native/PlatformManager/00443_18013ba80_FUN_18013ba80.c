
void FUN_18013ba80(longlong param_1,undefined4 param_2)

{
  code *pcVar1;
  
  func_0x0001801418ee();
  func_0x00018013bb21();
  LOCK();
  UNLOCK();
  LOCK();
  UNLOCK();
  LOCK();
  UNLOCK();
  func_0x00018013b689(param_1 + -0xbee10dcf1117cf2,param_2);
  pcVar1 = (code *)swi(3);
  (*pcVar1)();
  return;
}

