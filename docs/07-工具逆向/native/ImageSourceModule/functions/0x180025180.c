// rea decompile_all
// name: FUN_180025180
// address: 0x180025180
// body: available
// range: 0x180025180-0x1800254f8 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x1800251fc with no resolved callee; its no-return basis is unknown.; Ghidra Listing reports a terminal call at 0x1800254f8 with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


longlong *
FUN_180025180(longlong *param_1,ulonglong param_2,ulonglong param_3,longlong *param_4,
             ulonglong param_5,ulonglong param_6)

{
  ulonglong uVar1;
  code *pcVar2;
  ulonglong uVar3;
  longlong *plVar4;
  longlong *plVar5;
  void *_Dst;
  void *_Src;
  ulonglong uVar6;
  size_t _Size;
  
  uVar1 = param_1[2];
  if ((uVar1 < param_2) || ((ulonglong)param_4[2] < param_5)) {
    std::_Xout_of_range("invalid string position");
    pcVar2 = (code *)swi(3);
    plVar4 = (longlong *)(*pcVar2)();
    return plVar4;
  }
  uVar6 = uVar1 - param_2;
  if (uVar6 < param_3) {
    param_3 = uVar6;
  }
  uVar3 = param_4[2] - param_5;
  if (uVar3 < param_6) {
    param_6 = uVar3;
  }
  if (-param_6 - 1 <= uVar1 - param_3) {
    std::_Xlength_error("string too long");
    pcVar2 = (code *)swi(3);
    plVar4 = (longlong *)(*pcVar2)();
    return plVar4;
  }
  uVar3 = (uVar1 - param_3) + param_6;
  _Size = uVar6 - param_3;
  if (uVar1 < uVar3) {
    FUN_180001e30(param_1,uVar3,'\0');
  }
  if (param_1 == param_4) {
    if (param_3 < param_6) {
      if (param_2 < param_5) {
        if (param_5 < param_2 + param_3) {
          plVar5 = param_1;
          plVar4 = param_1;
          if (0xf < (ulonglong)param_1[3]) {
            plVar5 = (longlong *)*param_1;
            plVar4 = (longlong *)*param_1;
          }
          if (param_3 != 0) {
            memmove((void *)((longlong)plVar5 + param_2),(void *)((longlong)plVar4 + param_5),
                    param_3);
          }
          plVar5 = param_1;
          plVar4 = param_1;
          if (0xf < (ulonglong)param_1[3]) {
            plVar5 = (longlong *)*param_1;
            plVar4 = (longlong *)*param_1;
          }
          if (_Size != 0) {
            memmove((void *)((longlong)plVar5 + param_6 + param_2),
                    (void *)((longlong)plVar4 + param_3 + param_2),_Size);
          }
          plVar5 = param_1;
          plVar4 = param_1;
          if (0xf < (ulonglong)param_1[3]) {
            plVar5 = (longlong *)*param_1;
            plVar4 = (longlong *)*param_1;
          }
          _Size = param_6 - param_3;
          if (_Size == 0) goto LAB_1800254b5;
          _Src = (void *)((longlong)plVar4 + param_6 + param_5);
          _Dst = (void *)((longlong)plVar5 + param_3 + param_2);
        }
        else {
          plVar5 = param_1;
          plVar4 = param_1;
          if (0xf < (ulonglong)param_1[3]) {
            plVar5 = (longlong *)*param_1;
            plVar4 = (longlong *)*param_1;
          }
          if (_Size != 0) {
            memmove((void *)((longlong)plVar5 + param_6 + param_2),
                    (void *)((longlong)plVar4 + param_3 + param_2),_Size);
          }
          plVar5 = param_1;
          plVar4 = param_1;
          if (0xf < (ulonglong)param_1[3]) {
            plVar5 = (longlong *)*param_1;
            plVar4 = (longlong *)*param_1;
          }
          if (param_6 == 0) goto LAB_1800254b5;
          _Dst = (void *)((longlong)plVar5 + param_2);
          _Src = (void *)((longlong)plVar4 + param_6 + (param_5 - param_3));
          _Size = param_6;
        }
      }
      else {
        plVar5 = param_1;
        plVar4 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          plVar5 = (longlong *)*param_1;
          plVar4 = (longlong *)*param_1;
        }
        if (_Size != 0) {
          memmove((void *)((longlong)plVar5 + param_6 + param_2),
                  (void *)((longlong)plVar4 + param_3 + param_2),_Size);
        }
        plVar5 = param_1;
        plVar4 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          plVar5 = (longlong *)*param_1;
          plVar4 = (longlong *)*param_1;
        }
        if (param_6 == 0) goto LAB_1800254b5;
        _Src = (void *)((longlong)plVar4 + param_5);
        _Dst = (void *)((longlong)plVar5 + param_2);
        _Size = param_6;
      }
    }
    else {
      plVar5 = param_1;
      plVar4 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        plVar5 = (longlong *)*param_1;
        plVar4 = (longlong *)*param_1;
      }
      if (param_6 != 0) {
        memmove((void *)((longlong)plVar5 + param_2),(void *)((longlong)plVar4 + param_5),param_6);
      }
      plVar5 = param_1;
      plVar4 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        plVar5 = (longlong *)*param_1;
        plVar4 = (longlong *)*param_1;
      }
      if (_Size == 0) goto LAB_1800254b5;
      _Src = (void *)((longlong)plVar4 + param_3 + param_2);
      _Dst = (void *)((longlong)plVar5 + param_6 + param_2);
    }
    memmove(_Dst,_Src,_Size);
  }
  else {
    plVar5 = param_1;
    plVar4 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      plVar5 = (longlong *)*param_1;
      plVar4 = (longlong *)*param_1;
    }
    if (_Size != 0) {
      memmove((void *)((longlong)plVar5 + param_6 + param_2),
              (void *)((longlong)plVar4 + param_3 + param_2),_Size);
    }
    if (0xf < (ulonglong)param_4[3]) {
      param_4 = (longlong *)*param_4;
    }
    plVar4 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      plVar4 = (longlong *)*param_1;
    }
    if (param_6 != 0) {
      memcpy((void *)((longlong)plVar4 + param_2),(void *)((longlong)param_4 + param_5),param_6);
    }
  }
LAB_1800254b5:
  param_1[2] = uVar3;
  plVar4 = param_1;
  if (0xf < (ulonglong)param_1[3]) {
    plVar4 = (longlong *)*param_1;
  }
  *(undefined1 *)((longlong)plVar4 + uVar3) = 0;
  return param_1;
}

