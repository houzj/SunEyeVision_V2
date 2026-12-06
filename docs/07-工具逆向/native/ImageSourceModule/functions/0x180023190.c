// rea decompile_all
// name: CMyAlgorithmManager::UpdateImageFilesListFromDir
// address: 0x180023190
// body: available
// range: 0x180023190-0x1800233f5 inclusive
// range: 0x180023407-0x180023433 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* public: int __cdecl CMyAlgorithmManager::UpdateImageFilesListFromDir(class
   std::basic_string<char,struct std::char_traits<char>,class std::allocator<char> >) __ptr64 */

int __thiscall
CMyAlgorithmManager::UpdateImageFilesListFromDir(CMyAlgorithmManager *this,char *param_2)

{
  LPCRITICAL_SECTION lpCriticalSection;
  undefined8 *puVar1;
  ulonglong *puVar2;
  char *pcVar3;
  LPCSTR pCVar4;
  LPCRITICAL_SECTION p_Var5;
  undefined4 uVar6;
  undefined4 uVar7;
  undefined1 auStack_c8 [48];
  undefined4 local_98;
  undefined8 *local_90;
  undefined8 *puStack_88;
  undefined8 local_80;
  CMyAlgorithmManager *local_78;
  LPCRITICAL_SECTION local_70;
  undefined8 local_68;
  undefined8 local_50;
  LPCRITICAL_SECTION local_48;
  undefined8 local_40;
  char *local_38;
  ulonglong local_30;
  
                    /* 0x23190  49
                       ?UpdateImageFilesListFromDir@CMyAlgorithmManager@@QEAAHV?$basic_string@DU?$char_traits@D@std@@V?$allocator@D@2@@std@@@Z
                        */
  local_50 = 0xfffffffffffffffe;
  local_30 = DAT_18003c000 ^ (ulonglong)auStack_c8;
  uVar7 = 0;
  local_98 = 0;
  pcVar3 = param_2;
  if (0xf < *(ulonglong *)(param_2 + 0x18)) {
    pcVar3 = *(char **)param_2;
  }
  local_78 = this;
  local_38 = param_2;
  if (*pcVar3 == '\0') {
    local_98 = 0xe0000001;
    if (0xf < *(ulonglong *)(param_2 + 0x18)) {
      operator_delete(*(void **)param_2);
    }
    param_2[0x18] = '\x0f';
    param_2[0x19] = '\0';
    param_2[0x1a] = '\0';
    param_2[0x1b] = '\0';
    param_2[0x1c] = '\0';
    param_2[0x1d] = '\0';
    param_2[0x1e] = '\0';
    param_2[0x1f] = '\0';
    param_2[0x10] = '\0';
    param_2[0x11] = '\0';
    param_2[0x12] = '\0';
    param_2[0x13] = '\0';
    param_2[0x14] = '\0';
    param_2[0x15] = '\0';
    param_2[0x16] = '\0';
    param_2[0x17] = '\0';
    *param_2 = '\0';
    return -0x1fffffff;
  }
  lpCriticalSection = (LPCRITICAL_SECTION)(this + 0x25cc8);
  local_40 = 0;
  local_48 = lpCriticalSection;
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  pCVar4 = param_2;
  if (0xf < *(ulonglong *)(param_2 + 0x18)) {
    pCVar4 = *(LPCSTR *)param_2;
  }
  puVar2 = FUN_18000ac20((ulonglong *)&local_70,pCVar4);
  GetImageFilesPathNameFromDir(this,&local_90,puVar2);
  uVar6 = 0;
  if (*(int *)(this + 0x25ad0) == 1) {
    p_Var5 = (LPCRITICAL_SECTION)(this + 0x248e8);
    local_68 = 0;
    local_70 = p_Var5;
    if (p_Var5 != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(p_Var5);
    }
    uVar7 = *(undefined4 *)(this + 0x248c8);
    UpdateImageCircleList
              (this,(vector<std::basic_string<char,std::char_traits<char>,std::allocator<char>_>,std::allocator<std::basic_string<char,std::char_traits<char>,std::allocator<char>_>_>_>
                     *)&local_90,(ImitateCircleList *)(this + 0x248c0));
    uVar6 = 0;
LAB_180023304:
    if (p_Var5 != (LPCRITICAL_SECTION)0x0) {
      LeaveCriticalSection(p_Var5);
    }
  }
  else if (*(int *)(this + 0x25ad0) == 2) {
    p_Var5 = (LPCRITICAL_SECTION)(this + 0x24898);
    local_68 = 0;
    local_70 = p_Var5;
    if (p_Var5 != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(p_Var5);
    }
    uVar6 = *(undefined4 *)(this + 0x24878);
    UpdateImageCircleList
              (this,(vector<std::basic_string<char,std::char_traits<char>,std::allocator<char>_>,std::allocator<std::basic_string<char,std::char_traits<char>,std::allocator<char>_>_>_>
                     *)&local_90,(ImitateCircleList *)(this + 0x24870));
    uVar7 = 0;
    goto LAB_180023304;
  }
  if (*(int *)(this + 0x25ad0) == 1) {
    p_Var5 = (LPCRITICAL_SECTION)(this + 0x248e8);
    if (p_Var5 != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(p_Var5);
    }
    *(undefined4 *)(this + 0x248c8) = uVar7;
  }
  else {
    if (*(int *)(this + 0x25ad0) != 2) goto LAB_18002336b;
    p_Var5 = (LPCRITICAL_SECTION)(this + 0x24898);
    if (p_Var5 != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(p_Var5);
    }
    *(undefined4 *)(this + 0x24878) = uVar6;
  }
  if (p_Var5 != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(p_Var5);
  }
LAB_18002336b:
  puVar1 = local_90;
  if (local_90 != (undefined8 *)0x0) {
    for (; puVar1 != puStack_88; puVar1 = puVar1 + 4) {
      if (0xf < (ulonglong)puVar1[3]) {
        operator_delete((void *)*puVar1);
      }
      puVar1[3] = 0xf;
      puVar1[2] = 0;
      *(undefined1 *)puVar1 = 0;
    }
    operator_delete(local_90);
    local_90 = (undefined8 *)0x0;
    puStack_88 = (undefined8 *)0x0;
    local_80 = 0;
  }
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  if (0xf < *(ulonglong *)(param_2 + 0x18)) {
    operator_delete(*(void **)param_2);
  }
  param_2[0x18] = '\x0f';
  param_2[0x19] = '\0';
  param_2[0x1a] = '\0';
  param_2[0x1b] = '\0';
  param_2[0x1c] = '\0';
  param_2[0x1d] = '\0';
  param_2[0x1e] = '\0';
  param_2[0x1f] = '\0';
  param_2[0x10] = '\0';
  param_2[0x11] = '\0';
  param_2[0x12] = '\0';
  param_2[0x13] = '\0';
  param_2[0x14] = '\0';
  param_2[0x15] = '\0';
  param_2[0x16] = '\0';
  param_2[0x17] = '\0';
  *param_2 = '\0';
  return 0;
}

