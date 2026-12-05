
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* Library Function - Single Match
    __report_gsfailure
   
   Library: Visual Studio 2012 Release */

void __cdecl __report_gsfailure(uintptr_t _StackCookie)

{
  code *pcVar1;
  BOOL BVar2;
  undefined1 *puVar3;
  undefined1 auStack_38 [8];
  undefined1 auStack_30 [48];
  
  puVar3 = auStack_38;
  BVar2 = IsProcessorFeaturePresent(0x17);
  if (BVar2 != 0) {
    pcVar1 = (code *)swi(0x29);
    (*pcVar1)(2);
    puVar3 = auStack_30;
  }
  *(undefined8 *)(puVar3 + -8) = 0x1801e8e3a;
  __crtCapturePreviousContext((CONTEXT *)&DAT_1802b1ac0);
  _DAT_1802b1a30 = *(undefined8 *)(puVar3 + 0x38);
  _DAT_1802b1b58 = puVar3 + 0x40;
  _DAT_1802b1b40 = *(undefined8 *)(puVar3 + 0x40);
  _DAT_1802b1a20 = 0xc0000409;
  _DAT_1802b1a24 = 1;
  _DAT_1802b1a38 = 1;
  DAT_1802b1a40 = 2;
  *(undefined8 *)(puVar3 + 0x20) = DAT_1802a6230;
  *(undefined8 *)(puVar3 + 0x28) = DAT_1802a6238;
  *(undefined8 *)(puVar3 + -8) = 0x1801e8edc;
  DAT_1802b1bb8 = _DAT_1802b1a30;
  __raise_securityfailure(&PTR_DAT_180219ff8);
  return;
}

