// rea decompile_all
// name: FUN_180024700
// address: 0x180024700
// body: available
// range: 0x180024700-0x180024828 inclusive
// range: 0x18002482a-0x18002495e inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180024823 to EXTERNAL:0xc3 MSVCP120.DLL::std::_Xbad_alloc (external=true, thunk=false, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int FUN_180024700(basic_streambuf<char,std::char_traits<char>_> *param_1,int param_2)

{
  __uint64 _Var1;
  basic_streambuf<char,std::char_traits<char>_> bVar2;
  void *_Src;
  undefined8 uVar3;
  char *pcVar4;
  void *_Dst;
  ulonglong uVar5;
  longlong lVar6;
  int iVar7;
  ulonglong uVar8;
  
  if ((*(uint *)(param_1 + 0x70) & 2) != 0) {
    return -1;
  }
  if (param_2 == -1) {
    return 0;
  }
  if ((*(uint *)(param_1 + 0x70) & 8) != 0) {
    uVar8 = **(ulonglong **)(param_1 + 0x40);
    if ((uVar8 != 0) && (uVar5 = *(ulonglong *)(param_1 + 0x68), uVar8 < uVar5)) {
      iVar7 = **(int **)(param_1 + 0x58);
      **(ulonglong **)(param_1 + 0x40) = uVar5;
      **(int **)(param_1 + 0x58) = (iVar7 + (int)uVar8) - (int)uVar5;
    }
  }
  uVar8 = **(ulonglong **)(param_1 + 0x40);
  if ((uVar8 != 0) && (uVar8 < (longlong)**(int **)(param_1 + 0x58) + uVar8)) {
    pcVar4 = std::basic_streambuf<char,std::char_traits<char>_>::_Pninc(param_1);
    *pcVar4 = (char)param_2;
    return param_2;
  }
  if (uVar8 == 0) {
    uVar8 = 0;
  }
  else {
    uVar8 = ((longlong)**(int **)(param_1 + 0x58) - **(longlong **)(param_1 + 0x18)) + uVar8;
  }
  uVar5 = uVar8 >> 1;
  if (uVar5 < 0x20) {
    uVar5 = 0x20;
  }
  else if (uVar5 == 0) {
    return -1;
  }
  do {
    if (uVar8 <= 0x7fffffff - uVar5) break;
    uVar5 = uVar5 >> 1;
  } while (uVar5 != 0);
  if (uVar5 == 0) {
    return -1;
  }
  _Var1 = uVar5 + uVar8;
  _Dst = (void *)0x0;
  if ((_Var1 != 0) && (_Dst = operator_new(_Var1), _Dst == (void *)0x0)) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  _Src = (void *)**(undefined8 **)(param_1 + 0x18);
  iVar7 = (int)_Dst;
  if ((uVar8 == 0) || (memcpy(_Dst,_Src,uVar8), uVar8 == 0)) {
    *(void **)(param_1 + 0x68) = _Dst;
    **(undefined8 **)(param_1 + 0x20) = _Dst;
    **(undefined8 **)(param_1 + 0x40) = _Dst;
    **(int **)(param_1 + 0x58) = (int)_Var1;
    bVar2 = param_1[0x70];
    **(undefined8 **)(param_1 + 0x18) = _Dst;
    if (((byte)bVar2 & 4) == 0) {
      **(undefined8 **)(param_1 + 0x38) = _Dst;
      **(undefined4 **)(param_1 + 0x50) = 1;
    }
    else {
      **(undefined8 **)(param_1 + 0x38) = 0;
      **(int **)(param_1 + 0x50) = iVar7;
    }
  }
  else {
    *(longlong *)(param_1 + 0x68) =
         (longlong)_Dst + (*(longlong *)(param_1 + 0x68) - (longlong)_Src);
    lVar6 = **(longlong **)(param_1 + 0x40);
    **(longlong **)(param_1 + 0x20) =
         (longlong)_Dst + (**(longlong **)(param_1 + 0x20) - (longlong)_Src);
    lVar6 = (lVar6 - (longlong)_Src) + (longlong)_Dst;
    **(longlong **)(param_1 + 0x40) = lVar6;
    **(int **)(param_1 + 0x58) = (iVar7 - (int)lVar6) + (int)_Var1;
    if (((byte)param_1[0x70] & 4) == 0) {
      uVar3 = **(undefined8 **)(param_1 + 0x40);
      lVar6 = **(longlong **)(param_1 + 0x38);
      **(undefined8 **)(param_1 + 0x18) = _Dst;
      lVar6 = (lVar6 - (longlong)_Src) + (longlong)_Dst;
      **(longlong **)(param_1 + 0x38) = lVar6;
      **(int **)(param_1 + 0x50) = ((int)uVar3 - (int)lVar6) + 1;
    }
    else {
      **(undefined8 **)(param_1 + 0x18) = _Dst;
      **(undefined8 **)(param_1 + 0x38) = 0;
      **(int **)(param_1 + 0x50) = iVar7;
    }
  }
  if (((byte)param_1[0x70] & 1) != 0) {
    operator_delete(_Src);
  }
  *(uint *)(param_1 + 0x70) = *(uint *)(param_1 + 0x70) | 1;
  pcVar4 = std::basic_streambuf<char,std::char_traits<char>_>::_Pninc(param_1);
  *pcVar4 = (char)param_2;
  return param_2;
}

