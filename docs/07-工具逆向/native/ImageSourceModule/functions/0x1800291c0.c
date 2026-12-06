// rea decompile_all
// name: _CRT_INIT
// address: 0x1800291c0
// body: available
// range: 0x1800291c0-0x18002940a inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* Library Function - Single Match
    _CRT_INIT
   
   Library: Visual Studio 2012 Release */

undefined8 _CRT_INIT(undefined8 param_1,int param_2,undefined8 param_3)

{
  bool bVar1;
  void *pvVar2;
  int iVar3;
  BOOL BVar4;
  void *pvVar5;
  longlong *_Memory;
  longlong *plVar6;
  longlong *plVar7;
  PVOID pvVar8;
  code *pcVar9;
  longlong *plVar10;
  longlong *plVar11;
  bool bVar12;
  
  bVar1 = false;
  if (param_2 == 0) {
    if (DAT_18003c8d4 < 1) {
      return 0;
    }
    DAT_18003c8d4 = DAT_18003c8d4 + -1;
    do {
      pvVar5 = (void *)0x0;
      LOCK();
      bVar12 = DAT_18003cf88 == (void *)0x0;
      pvVar2 = StackBase;
      if (!bVar12) {
        pvVar5 = DAT_18003cf88;
        pvVar2 = DAT_18003cf88;
      }
      DAT_18003cf88 = pvVar2;
      UNLOCK();
      if (bVar12) goto LAB_18002922f;
    } while (pvVar5 != StackBase);
    bVar1 = true;
LAB_18002922f:
    if (DAT_18003cf90 == 2) {
      _Memory = DecodePointer(DAT_18003cfa8);
      if (_Memory != (longlong *)0x0) {
        plVar6 = DecodePointer(DAT_18003cfa0);
        plVar7 = plVar6;
        while (plVar6 = plVar6 + -1, _Memory <= plVar6) {
          if ((*plVar6 != 0) && (pvVar8 = EncodePointer((PVOID)0x0), (PVOID)*plVar6 != pvVar8)) {
            pcVar9 = DecodePointer((PVOID)*plVar6);
            pvVar8 = EncodePointer((PVOID)0x0);
            *plVar6 = (longlong)pvVar8;
            (*pcVar9)();
            plVar10 = DecodePointer(DAT_18003cfa8);
            plVar11 = DecodePointer(DAT_18003cfa0);
            if ((_Memory != plVar10) || (plVar7 != plVar11)) {
              plVar6 = plVar11;
              _Memory = plVar10;
              plVar7 = plVar11;
            }
          }
        }
        if (_Memory != (longlong *)0xffffffffffffffff) {
          free(_Memory);
        }
        DAT_18003cfa0 = EncodePointer((PVOID)0x0);
        DAT_18003cfa8 = DAT_18003cfa0;
      }
      DAT_18003cf90 = 0;
      if (!bVar1) {
        LOCK();
        DAT_18003cf88 = (void *)0x0;
        UNLOCK();
      }
    }
    else {
      _amsg_exit(0x1f);
    }
  }
  else if (param_2 == 1) {
    bVar1 = false;
    do {
      pvVar5 = (void *)0x0;
      LOCK();
      bVar12 = DAT_18003cf88 == (void *)0x0;
      pvVar2 = StackBase;
      if (!bVar12) {
        pvVar5 = DAT_18003cf88;
        pvVar2 = DAT_18003cf88;
      }
      DAT_18003cf88 = pvVar2;
      UNLOCK();
      if (bVar12) goto LAB_180029355;
    } while (pvVar5 != StackBase);
    bVar1 = true;
LAB_180029355:
    if (DAT_18003cf90 == 0) {
      DAT_18003cf90 = 1;
      iVar3 = _initterm_e(&DAT_18002d6a8,&DAT_18002d6c0);
      if (iVar3 != 0) {
        return 0;
      }
      _initterm(&DAT_18002d670,&DAT_18002d6a0);
      DAT_18003cf90 = 2;
    }
    else {
      _amsg_exit(0x1f);
    }
    if (!bVar1) {
      LOCK();
      DAT_18003cf88 = (void *)0x0;
      UNLOCK();
    }
    if ((DAT_18003cf98 != (code *)0x0) &&
       (BVar4 = _IsNonwritableInCurrentImage((PBYTE)&DAT_18003cf98), BVar4 != 0)) {
      (*DAT_18003cf98)(param_1,2,param_3);
    }
    DAT_18003c8d4 = DAT_18003c8d4 + 1;
  }
  return 1;
}

