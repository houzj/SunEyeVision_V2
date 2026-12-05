// rea decompile_all
// name: CMyAlgorithmManager::ConvertFtp2Abs
// address: 0x18001d4c0
// body: available
// range: 0x18001d4c0-0x18001d5ee inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Type propagation algorithm not settling */
/* public: class std::basic_string<char,struct std::char_traits<char>,class std::allocator<char> >
   __cdecl CMyAlgorithmManager::ConvertFtp2Abs(char const * __ptr64) __ptr64 */

char * __thiscall CMyAlgorithmManager::ConvertFtp2Abs(CMyAlgorithmManager *this,char *param_1)

{
  undefined1 *puVar1;
  undefined1 *puVar2;
  size_t _Size;
  char *in_R8;
  ulonglong uVar3;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  undefined8 local_40;
  ulonglong local_38 [2];
  ulonglong local_28;
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x1d4c0  12
                       ?ConvertFtp2Abs@CMyAlgorithmManager@@QEAA?AV?$basic_string@DU?$char_traits@D@std@@V?$allocator@D@2@@std@@PEBD@Z
                        */
  local_40 = 0xfffffffffffffffe;
  local_18 = DAT_18003c000 ^ (ulonglong)auStack_68;
  local_48 = 0;
  local_20 = 0xf;
  local_28 = 0;
  local_38[0]._0_1_ = 0;
  if (*in_R8 == '\0') {
    uVar3 = 0;
  }
  else {
    uVar3 = 0xffffffffffffffff;
    do {
      uVar3 = uVar3 + 1;
    } while (in_R8[uVar3] != '\0');
  }
  FUN_180001aa0(local_38,in_R8,uVar3);
  if (local_28 < 5) {
    local_28 = 0;
    puVar1 = (undefined1 *)local_38;
    if (0xf < local_20) {
      puVar1 = (undefined1 *)CONCAT71(local_38[0]._1_7_,(undefined1)local_38[0]);
    }
    *puVar1 = 0;
  }
  else {
    puVar1 = (undefined1 *)CONCAT71(local_38[0]._1_7_,(undefined1)local_38[0]);
    puVar2 = (undefined1 *)local_38;
    if (0xf < local_20) {
      puVar2 = puVar1;
    }
    _Size = local_28 - 4;
    if (_Size != 0) {
      memmove(puVar2,puVar2 + 4,_Size);
      puVar1 = (undefined1 *)CONCAT71(local_38[0]._1_7_,(undefined1)local_38[0]);
    }
    puVar2 = (undefined1 *)local_38;
    if (0xf < local_20) {
      puVar2 = puVar1;
    }
    local_28 = _Size;
    puVar2[_Size] = 0;
  }
  FUN_180026c40((ulonglong *)param_1,"/var/ftp/vmfile",local_38);
  if (0xf < local_20) {
    operator_delete((void *)CONCAT71(local_38[0]._1_7_,(undefined1)local_38[0]));
  }
  return param_1;
}

