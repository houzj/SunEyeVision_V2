// rea decompile_all
// name: FUN_1800282c0
// address: 0x1800282c0
// body: available
// range: 0x1800282c0-0x18002851d inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800282c0(void **param_1,void **param_2,undefined *param_3)

{
  void **_Src;
  void **_Dst;
  void **_Src_00;
  void **ppvVar1;
  char cVar2;
  undefined1 auStack_88 [32];
  undefined8 local_68;
  void *local_60 [2];
  void *local_50;
  void *local_48;
  ulonglong local_40;
  
  if (param_1 != param_2) {
    local_68 = 0xfffffffffffffffe;
    local_40 = DAT_18003c000 ^ (ulonglong)auStack_88;
    _Src_00 = param_1;
    while (_Src_00 = _Src_00 + 4, _Src_00 != param_2) {
      local_48 = (void *)0xf;
      local_50 = (void *)0x0;
      local_60[0] = (void *)((ulonglong)local_60[0] & 0xffffffffffffff00);
      if (_Src_00[3] < (void *)0x10) {
        if ((longlong)_Src_00[2] + 1U != 0) {
          memmove(local_60,_Src_00,(longlong)_Src_00[2] + 1U);
        }
      }
      else {
        local_60[0] = *_Src_00;
        *_Src_00 = (void *)0x0;
      }
      local_50 = _Src_00[2];
      local_48 = _Src_00[3];
      _Src_00[3] = (void *)0xf;
      _Src_00[2] = (void *)0x0;
      *(undefined1 *)_Src_00 = 0;
      cVar2 = (*(code *)param_3)(local_60,param_1);
      if (cVar2 == '\0') {
        cVar2 = (*(code *)param_3)(local_60,_Src_00 + -4);
        ppvVar1 = _Src_00 + -4;
        _Dst = _Src_00;
        while (_Src = ppvVar1, cVar2 != '\0') {
          if (_Dst != _Src) {
            if ((void *)0xf < _Dst[3]) {
              operator_delete(*_Dst);
            }
            _Dst[3] = (void *)0xf;
            _Dst[2] = (void *)0x0;
            *(undefined1 *)_Dst = 0;
            if (_Src[3] < (void *)0x10) {
              if ((longlong)_Src[2] + 1U != 0) {
                memmove(_Dst,_Src,(longlong)_Src[2] + 1U);
              }
            }
            else {
              *_Dst = *_Src;
              *_Src = (void *)0x0;
            }
            _Dst[2] = _Src[2];
            _Dst[3] = _Src[3];
            _Src[3] = (void *)0xf;
            _Src[2] = (void *)0x0;
            *(undefined1 *)_Src = 0;
          }
          cVar2 = (*(code *)param_3)(local_60,_Src + -4);
          ppvVar1 = _Src + -4;
          _Dst = _Src;
        }
        if (_Dst != local_60) {
          if ((void *)0xf < _Dst[3]) {
            operator_delete(*_Dst);
          }
          _Dst[3] = (void *)0xf;
          _Dst[2] = (void *)0x0;
          *(undefined1 *)_Dst = 0;
          if (local_48 < (void *)0x10) {
            if ((longlong)local_50 + 1U != 0) {
              memmove(_Dst,local_60,(longlong)local_50 + 1U);
            }
          }
          else {
            *_Dst = local_60[0];
            local_60[0] = (void *)0x0;
          }
          _Dst[2] = local_50;
          _Dst[3] = local_48;
          local_48 = (void *)0xf;
          local_50 = (void *)0x0;
          local_60[0] = (void *)((ulonglong)local_60[0] & 0xffffffffffffff00);
        }
      }
      else {
        FUN_180028de0(param_1,_Src_00,_Src_00 + 4);
        if (param_1 != local_60) {
          if ((void *)0xf < param_1[3]) {
            operator_delete(*param_1);
          }
          param_1[3] = (void *)0xf;
          param_1[2] = (void *)0x0;
          *(undefined1 *)param_1 = 0;
          FUN_180001c70(param_1,local_60);
        }
      }
      if ((void *)0xf < local_48) {
        operator_delete(local_60[0]);
      }
    }
  }
  return;
}

