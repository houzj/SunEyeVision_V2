
uint FUN_180090944(void)

{
  byte bVar1;
  uint uVar2;
  longlong lVar3;
  uint uVar4;
  
  uVar2 = uRam0000000180853be4;
  uVar4 = uRam0000000180853be4 & 0xffff;
  do {
    lVar3 = func_0x000180145d80();
    lVar3 = lVar3 - (ulonglong)uVar4;
  } while ((int)lVar3 == 0);
  if (uVar4 != 0) {
    lVar3 = lVar3 * (ulonglong)uVar4;
  }
  bVar1 = (byte)uVar2 & 7;
  uRam0000000180853be4 = (int)((ulonglong)lVar3 >> 0x20) + (int)lVar3;
  return uRam0000000180853be4 >> (0x1f - bVar1 & 0x1f) | uRam0000000180853be4 << bVar1;
}

