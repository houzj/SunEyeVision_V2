// rea decompile_all
// name: FUN_1800109f0
// address: 0x1800109f0
// body: available
// range: 0x1800109f0-0x180010b2c inclusive
// range: 0x180010b30-0x180010bc9 inclusive
// range: 0x180010bd9-0x180010c22 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800109f0(undefined8 *param_1,int param_2,undefined8 *param_3)

{
  size_t _Size;
  char *_Src;
  errno_t eVar1;
  longlong lVar2;
  ulonglong uVar3;
  size_t _Size_00;
  undefined1 auStack_2b8 [32];
  int local_298;
  undefined8 *local_290;
  void *local_288;
  size_t sStack_280;
  undefined8 *local_278;
  undefined8 local_270;
  undefined **local_268;
  char *local_260;
  size_t local_258;
  ulonglong local_250;
  char local_248 [512];
  ulonglong local_48;
  
  local_270 = 0xfffffffffffffffe;
  local_48 = DAT_18005c000 ^ (ulonglong)auStack_2b8;
  local_298 = param_2;
  local_290 = param_3;
  local_278 = param_1;
  memset(&local_268,0,0x218);
  local_268 = fmt::v5::basic_memory_buffer<char,500,std::allocator<char>_>::vftable;
  local_260 = local_248;
  uVar3 = 500;
  local_250 = 500;
  _Size_00 = 0xffffffffffffffff;
  do {
    _Src = local_260;
    local_258 = uVar3;
    eVar1 = strerror_s(local_260,uVar3,param_2);
    if (eVar1 == 0) {
      lVar2 = -1;
      do {
        lVar2 = lVar2 + 1;
      } while (_Src[lVar2] != '\0');
      if (lVar2 != uVar3 - 1) {
        local_288 = (void *)*param_3;
        _Size = param_3[1];
        lVar2 = param_1[2];
        uVar3 = _Size + lVar2;
        sStack_280 = _Size;
        if ((ulonglong)param_1[3] < uVar3) {
          (**(code **)*param_1)(param_1,uVar3);
        }
        param_1[2] = uVar3;
        memmove((void *)(param_1[1] + lVar2),local_288,_Size);
        lVar2 = param_1[2];
        uVar3 = lVar2 + 2;
        if ((ulonglong)param_1[3] < uVar3) {
          (**(code **)*param_1)(param_1,uVar3);
        }
        param_1[2] = uVar3;
        memmove((void *)(param_1[1] + lVar2),&DAT_180047ff8,2);
        if (*_Src == '\0') {
          _Size_00 = 0;
        }
        else {
          do {
            _Size_00 = _Size_00 + 1;
          } while (_Src[_Size_00] != '\0');
        }
        lVar2 = param_1[2];
        uVar3 = _Size_00 + lVar2;
        if ((ulonglong)param_1[3] < uVar3) {
          (**(code **)*param_1)(param_1,uVar3);
        }
        param_1[2] = uVar3;
        memmove((void *)(param_1[1] + lVar2),_Src,_Size_00);
        local_268 = fmt::v5::basic_memory_buffer<char,500,std::allocator<char>_>::vftable;
        if (local_260 != local_248) {
          operator_delete(local_260);
        }
        return;
      }
    }
    else if (eVar1 != 0x22) {
      local_268 = fmt::v5::basic_memory_buffer<char,500,std::allocator<char>_>::vftable;
      if (local_260 != local_248) {
        operator_delete(local_260);
      }
      local_288 = (void *)*param_3;
      sStack_280 = param_3[1];
      FUN_180010890(param_1,param_2,&local_288);
      return;
    }
    uVar3 = local_258 * 2;
    if (local_250 < uVar3) {
      (*(code *)*local_268)(&local_268,uVar3);
    }
  } while( true );
}

