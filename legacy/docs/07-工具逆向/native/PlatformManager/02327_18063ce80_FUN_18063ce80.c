
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18063ce80(void)

{
  int iVar1;
  undefined4 *puVar2;
  undefined1 auStack_248 [32];
  undefined8 uStack_228;
  undefined1 auStack_220 [16];
  undefined8 uStack_210;
  undefined8 uStack_208;
  undefined1 auStack_200 [56];
  undefined1 auStack_1c8 [432];
  ulonglong uStack_18;
  
  uStack_228 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_248;
  iVar1 = GetDynamicTimeZoneInformation(auStack_1c8);
  if (iVar1 == -1) {
    uStack_208 = 0xf;
    uStack_210 = 0;
    auStack_220[0] = 0;
    FUN_180577de0(auStack_220,&UNK_1807e3df0,0x1e);
    puVar2 = (undefined4 *)_errno();
    FUN_18063ca70(auStack_200,auStack_220,*puVar2);
    func_0x0001807464e2(auStack_200,&UNK_18084e428);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_248);
  return;
}

