
void FUN_18075fdb0(void)

{
  undefined8 uVar1;
  undefined1 auStackX_8 [32];
  
  if (0xf < uRam00000001808521e0) {
    uVar1 = CONCAT71(uRam00000001808521c9,uRam00000001808521c8);
    func_0x000180578340(auStackX_8);
    func_0x000180571040(auStackX_8,0x1808521c8);
    func_0x000180578340(auStackX_8);
    func_0x000180745cac(uVar1);
  }
  uRam00000001808521e0 = 0xf;
  uRam00000001808521d8 = 0;
  uRam00000001808521c8 = 0;
  return;
}

