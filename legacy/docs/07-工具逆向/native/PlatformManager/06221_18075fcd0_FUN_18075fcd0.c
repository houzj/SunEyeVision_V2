
void FUN_18075fcd0(void)

{
  undefined8 uVar1;
  undefined1 auStackX_8 [32];
  
  if (0xf < uRam00000001808521b8) {
    uVar1 = CONCAT71(uRam00000001808521a1,uRam00000001808521a0);
    func_0x000180578340(auStackX_8);
    func_0x000180571040(auStackX_8,0x1808521a0);
    func_0x000180578340(auStackX_8);
    func_0x000180745cac(uVar1);
  }
  uRam00000001808521b8 = 0xf;
  uRam00000001808521b0 = 0;
  uRam00000001808521a0 = 0;
  return;
}

