
void FUN_180745d50(undefined8 param_1)

{
  iRam0000000180879130 = IsDebuggerPresent();
  func_0x00018074672a(1);
  func_0x000180746730(param_1);
  if (iRam0000000180879130 == 0) {
    func_0x00018074672a(1);
  }
                    /* WARNING: Could not recover jumptable at 0x000180746736. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __crtTerminateProcess(0xc0000409);
  return;
}

