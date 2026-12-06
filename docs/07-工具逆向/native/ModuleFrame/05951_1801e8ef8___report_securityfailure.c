
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* Library Function - Single Match
    __report_securityfailure
   
   Library: Visual Studio 2012 Release */

void __report_securityfailure(undefined4 param_1)

{
  code *pcVar1;
  BOOL BVar2;
  undefined1 *puVar3;
  undefined1 auStack_28 [8];
  undefined1 auStack_20 [32];
  
  puVar3 = auStack_28;
  BVar2 = IsProcessorFeaturePresent(0x17);
  if (BVar2 != 0) {
    pcVar1 = (code *)swi(0x29);
    (*pcVar1)(param_1);
    puVar3 = auStack_20;
  }
  *(undefined8 *)(puVar3 + -8) = 0x1801e8f22;
  __crtCaptureCurrentContext((CONTEXT *)&DAT_1802b1ac0);
  _DAT_1802b1a30 = *(undefined8 *)(puVar3 + 0x28);
  _DAT_1802b1b58 = puVar3 + 0x30;
  _DAT_1802b1a20 = 0xc0000409;
  _DAT_1802b1a24 = 1;
  _DAT_1802b1a38 = 1;
  DAT_1802b1a40 = (ulonglong)*(uint *)(puVar3 + 0x30);
  *(undefined8 *)(puVar3 + -8) = 0x1801e8f8e;
  DAT_1802b1bb8 = _DAT_1802b1a30;
  __raise_securityfailure(&PTR_DAT_180219ff8);
  return;
}

